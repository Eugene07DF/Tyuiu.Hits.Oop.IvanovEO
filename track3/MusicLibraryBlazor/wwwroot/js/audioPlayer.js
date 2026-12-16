window.musicPlayer = (function () {
    let audioEl = null;
    let audioCtx = null;
    let gainNode = null;
    let synthTimer = null;
    let isSynthPlaying = false;
    let currentVolume = 0.7;

    const notes = [220.0, 261.63, 293.66, 329.63, 392.0, 440.0];
    let stepIndex = 0;

    function ensureAudioElement() {
        if (!audioEl) {
            audioEl = new Audio();
            audioEl.preload = "metadata";
            audioEl.volume = currentVolume;
        }
    }

    function stopSynth() {
        isSynthPlaying = false;
        if (synthTimer) {
            clearInterval(synthTimer);
            synthTimer = null;
        }
    }

    function startSynth(seedText) {
        stopSynth();
        try {
            const AudioContextClass = window.AudioContext || window.webkitAudioContext;
            if (!AudioContextClass) return;

            if (!audioCtx) {
                audioCtx = new AudioContextClass();
                gainNode = audioCtx.createGain();
                gainNode.connect(audioCtx.destination);
            }
            if (audioCtx.state === "suspended") {
                audioCtx.resume();
            }

            let hash = 0;
            const str = seedText || "track";
            for (let i = 0; i < str.length; i++) {
                hash = ((hash << 5) - hash) + str.charCodeAt(i);
                hash |= 0;
            }
            stepIndex = Math.abs(hash) % notes.length;
            isSynthPlaying = true;

            const playTone = () => {
                if (!isSynthPlaying || !audioCtx || !gainNode) return;
                const now = audioCtx.currentTime;
                const osc = audioCtx.createOscillator();
                const env = audioCtx.createGain();

                osc.type = "triangle";
                const freq = notes[stepIndex % notes.length];
                osc.frequency.setValueAtTime(freq, now);

                const effectiveGain = Math.max(0.0001, currentVolume * 0.14);
                env.gain.setValueAtTime(0.0001, now);
                env.gain.exponentialRampToValueAtTime(effectiveGain, now + 0.04);
                env.gain.exponentialRampToValueAtTime(0.0001, now + 0.36);

                osc.connect(env);
                env.connect(gainNode);

                osc.start(now);
                osc.stop(now + 0.38);
                stepIndex++;
            };

            playTone();
            synthTimer = setInterval(playTone, 420);
        } catch {
            // Browser may block audio until user interaction
        }
    }

    return {
        loadAndPlay: function (trackId, title, audioUrl, shouldPlay, volume) {
            currentVolume = typeof volume === "number" ? volume : 0.7;
            ensureAudioElement();
            stopSynth();
            audioEl.pause();
            audioEl.volume = currentVolume;

            if (audioUrl && audioUrl.trim().length > 0) {
                audioEl.src = audioUrl.trim();
                audioEl.currentTime = 0;
                if (shouldPlay) {
                    audioEl.play().catch(() => {
                        startSynth(title || trackId);
                    });
                }
            } else {
                audioEl.removeAttribute("src");
                if (shouldPlay) {
                    startSynth(title || trackId);
                }
            }
        },

        resume: function (volume) {
            if (typeof volume === "number") {
                currentVolume = volume;
            }
            ensureAudioElement();
            if (audioEl.src) {
                audioEl.volume = currentVolume;
                audioEl.play().catch(() => {});
            } else {
                startSynth("resume");
            }
        },

        pause: function () {
            ensureAudioElement();
            audioEl.pause();
            stopSynth();
        },

        stop: function () {
            ensureAudioElement();
            audioEl.pause();
            audioEl.removeAttribute("src");
            stopSynth();
        },

        seek: function (seconds) {
            ensureAudioElement();
            if (audioEl.src && !Number.isNaN(audioEl.duration)) {
                audioEl.currentTime = Math.min(seconds, audioEl.duration);
            }
        },

        setVolume: function (volume) {
            currentVolume = Math.max(0, Math.min(1, volume));
            ensureAudioElement();
            audioEl.volume = currentVolume;
        }
    };
})();
