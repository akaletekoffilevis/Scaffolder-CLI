import { invoke } from '@tauri-apps/api/core';

document.getElementById('open-ui')?.addEventListener('click', async () => {
  try {
    await invoke('open_ui');
  } catch (e) {
    console.error(e);
  }
});