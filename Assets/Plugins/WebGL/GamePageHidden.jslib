// (2026-12-26 #AUTO-PAUSE1) Tells the game if its page was hidden since the last time it asked: another tab or app, a call, a
// locked screen. The first question starts the watch.
// (2026-12-29 #PAUSE-ASLEEP1) Only on phones and tablets: while the sound output sleeps, Unity keeps a list of the sounds that go on when
// it wakes up, and a pause of the game did not take them out of it: after a call the engine or a shot was heard over the pause. Now a
// sound that the game pauses meanwhile leaves the list. Only for Unity 2022 and newer: the older ones have no such list.
mergeInto(LibraryManager.library, {
  // (2026-12-30 #DESKTOP-SITE1) The page knows a phone or tablet whose browser says it is a computer (Android with "Desktop
  // site" ticked, an iPad): see "fingerDevice" in the page. Unity only reads what the browser says, so here, before the game
  // starts, it is told: Application.isMobilePlatform answers the same as the page, and the buttons on the screen show.
  GamePageWasHidden__postset: 'if (window.gameFingerDevice && Module.SystemInfo) Module.SystemInfo.mobile = true;',
  GamePageWasHidden__deps: ['$WEBAudio'],
  GamePageWasHidden: function () {
    var page = Module.gamePageWatch;
    if (!page) {
      page = Module.gamePageWatch = { hidden: false, phone: /iPhone|iPad|iPod|Android/i.test(navigator.userAgent)
        || (/Macintosh/.test(navigator.userAgent) && navigator.maxTouchPoints > 1) || !!window.gameFingerDevice };   // (2026-12-30 #DESKTOP-SITE1)
      document.addEventListener("visibilitychange", function () { if (document.hidden) page.hidden = true; });
      page.waits = function (channel) {
        return WEBAudio.soundsPendingContextResume.findIndex(function (sound) { return sound.channel === channel && !sound.clip; });
      };
    }
    if (page.phone && !WEBAudio.contextIsRunning && WEBAudio.soundsPendingContextResume) {
      WEBAudio.soundsPendingContextResume.forEach(function (sound) {
        var channel = sound.channel;
        if (sound.clip || channel.canLeaveTheList) return;
        channel.canLeaveTheList = true;
        var isPaused = channel.isPaused, pause = channel.pause;
        channel.isPaused = function () { return page.waits(channel) < 0 && isPaused.call(channel); };
        channel.pause = function () {
          var place = page.waits(channel);
          if (place < 0) pause.call(channel);
          else WEBAudio.soundsPendingContextResume.splice(place, 1);   // it is quiet already: it only has to stay so
        };
      });
    }
    var was = page.hidden;
    page.hidden = false;
    return was ? 1 : 0;
  }
});
