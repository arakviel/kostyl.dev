import type { components } from './schema'

export type Task = components["schemas"]["TaskResponse"]
export type Report = components["schemas"]["ProjectReportResponse"]

export async function getTasks(): Promise<Task[]> {
  const response = await fetch("/tasks")
  return (await response.json()) as Task[]
}

export async function getReport(projectId: number): Promise<Report> {
  const response = await fetch(`/projects/${projectId}/report`)
  return (await response.json()) as Report
}

export async function completeTask(id: number): Promise<void> {
  const response = await fetch(`/tasks/${id}/complete`, { method: "POST" })
  if (!response.ok) throw new Error(`Не вдалося завершити задачу ${id}`)
}

export async function searchTitles(query: string): Promise<string[]> {
  const response = await fetch(`/tasks/search?q=${encodeURIComponent(query)}`)
  return (await response.json()) as string[]
}
