import { createCliRenderer } from "@opentui/core";
import { mountApp } from "./app";

async function main(): Promise<void> {
  const renderer = await createCliRenderer({ exitOnCtrlC: true });
  try {
    mountApp(renderer);
  } catch (error) {
    console.error(error instanceof Error ? error.message : String(error));
    renderer.destroy();
    process.exitCode = 1;
  }
}

await main();
