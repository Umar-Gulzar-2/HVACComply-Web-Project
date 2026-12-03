(() => {
  const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';

  document.querySelectorAll('form[data-ajax-form]').forEach((form) => {
    form.addEventListener('submit', async (event) => {
      event.preventDefault();
      const button = form.querySelector('button[type="submit"]');
      const message = form.querySelector('.ajax-message');
      const oldText = button?.textContent;
      if (button) { button.disabled = true; button.textContent = 'Saving…'; }
      if (message) { message.textContent = ''; message.className = 'ajax-message'; }
      try {
        const response = await fetch(form.action, {
          method: form.method || 'POST',
          body: new FormData(form),
          headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });
        const contentType = response.headers.get('content-type') || '';
        if (!contentType.includes('application/json')) {
          if (response.redirected) { window.location.href = response.url; return; }
          const html = await response.text();
          if (message) { message.textContent = 'Please review the form and try again.'; message.classList.add('error'); }
          if (html.includes('validation-summary')) form.querySelector('.validation-summary')?.classList.add('has-errors');
          return;
        }
        const result = await response.json();
        if (!response.ok || !result.success) throw new Error(result.message || 'The request could not be saved.');
        if (message) { message.textContent = result.message || 'Saved.'; message.classList.add('success'); }
        if (result.redirectUrl) window.location.href = result.redirectUrl;
      } catch (error) {
        if (message) { message.textContent = error.message || 'A network error occurred.'; message.classList.add('error'); }
      } finally {
        if (button && !button.isConnected) return;
        if (button) { button.disabled = false; button.textContent = oldText || 'Save'; }
      }
    });
  });

  document.querySelectorAll('[data-post-url]').forEach((button) => {
    button.addEventListener('click', async () => {
      const message = button.dataset.confirm;
      if (message && !window.confirm(message)) return;
      const oldText = button.textContent;
      button.disabled = true;
      try {
        const body = new URLSearchParams({ id: button.dataset.id || '' });
        const response = await fetch(button.dataset.postUrl, {
          method: 'POST',
          headers: { 'Content-Type': 'application/x-www-form-urlencoded', 'RequestVerificationToken': token(), 'X-Requested-With': 'XMLHttpRequest' },
          body
        });
        const result = await response.json();
        if (!response.ok || !result.success) throw new Error(result.message || 'The request could not be completed.');
        const row = button.closest('.catalog-row, .case-row');
        if (row) row.style.opacity = '.45';
        if (result.redirectUrl) { window.location.href = result.redirectUrl; }
        else if (result.reload || result.status) { setTimeout(() => window.location.reload(), 250); }
        else if (row) row.remove();
        else window.location.reload();
      } catch (error) {
        window.alert(error.message || 'A network error occurred.');
        button.disabled = false;
        button.textContent = oldText;
      }
    });
  });

  // Real-time company notifications. The server authorizes the connection and assigns the company group.
  if (window.signalR && document.body.classList.contains('app-shell')) {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/company-notifications')
      .withAutomaticReconnect()
      .build();
    connection.on('CompanyNotification', (notification) => {
      const badge = document.getElementById('notification-count');
      if (badge && notification && notification.openCases !== undefined) {
        badge.textContent = String(notification.openCases);
        badge.hidden = Number(notification.openCases) < 1;
      }
      if (notification && notification.message) {
        const toast = document.getElementById('live-notification');
        if (toast) {
          toast.textContent = notification.title ? `${notification.title}: ${notification.message}` : notification.message;
          toast.hidden = false;
          window.clearTimeout(toast.dismissTimer);
          toast.dismissTimer = window.setTimeout(() => { toast.hidden = true; }, 6000);
        }
        window.dispatchEvent(new CustomEvent('hvac:notification', { detail: notification }));
      }
    });
    connection.start().catch((error) => console.warn('Live notifications unavailable:', error));
  }

  document.querySelectorAll('[data-local-filter]').forEach((input) => {
    const target = document.querySelector(input.dataset.localFilter);
    if (!target) return;
    input.addEventListener('input', () => {
      const q = input.value.trim().toLowerCase();
      target.querySelectorAll('[data-filter-text]').forEach((row) => {
        row.hidden = q && !row.dataset.filterText.toLowerCase().includes(q);
      });
    });
  });
})();
