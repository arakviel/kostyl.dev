// The texts of a scenario, for the narrator.
import fs from 'node:fs';

const project = process.argv[2];
const scenario = (await import(`${project}/scenario.mjs`)).default;
fs.writeFileSync(
  `${project}/build/lines.json`,
  JSON.stringify(scenario.steps.map(({ say, speak }) => ({ say, speak: speak ?? say })), null, 1),
);
