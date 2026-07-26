lucide.createIcons();

(function () {
  var html = document.documentElement;
  var saved = localStorage.getItem('theme');
  if (saved) html.setAttribute('data-theme', saved);

  var btn = document.getElementById('themeToggle');
  var icon = document.getElementById('themeIcon');
  if (btn && icon) {
    var setIcon = function (theme) {
      icon.setAttribute('data-lucide', theme === 'dark' ? 'sun' : 'moon');
      lucide.createIcons();
    };
    setIcon(html.getAttribute('data-theme') || 'light');
    btn.addEventListener('click', function () {
      var next = html.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
      html.setAttribute('data-theme', next);
      localStorage.setItem('theme', next);
      setIcon(next);
    });
  }

  setTimeout(function () {
    document.querySelectorAll('.alert-dismissible').forEach(function (el) {
      setTimeout(function () {
        var bsAlert = bootstrap.Alert.getOrCreateInstance(el);
        bsAlert.close();
      }, 5000);
    });
  }, 100);
})();
