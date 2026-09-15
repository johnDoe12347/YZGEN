export const config = await fetch("/src/config/env.json").then((r) => r.json());
