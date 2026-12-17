#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

fn main() {
    tauri::Builder::default()
        .invoke_handler(tauri::generate_handler![open_ui])
        .run(tauri::generate_context!())
        .expect("error while running tauri application");
}

#[tauri::command]
fn open_ui() -> Result<(), String> {
    // Lance `scaffold ui` dans un processus separe.
    std::process::Command::new("scaffold")
        .arg("ui")
        .spawn()
        .map_err(|e| e.to_string())?;
    Ok(())
}