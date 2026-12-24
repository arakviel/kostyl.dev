import type { components } from "./api/schema";

// типи беруться з openapi.json, руками їх не описують
export type Task = components["schemas"]["TaskResponse"];

const high = 2;

export async function loadUrgentTitles(): Promise<string[]> {
  const response = await fetch("/tasks");
  const tasks = (await response.json()) as Task[];

  return tasks.filter((task) => !task.isDone && task.priority === high).map((task) => task.title);
}
