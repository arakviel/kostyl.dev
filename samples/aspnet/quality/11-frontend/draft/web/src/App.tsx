import { useEffect, useState } from 'react'
import { completeTask, getReport, getTasks, type Report, type Task } from "./api/client"
import { TaskList } from "./components/TaskList"

export function App() {
  const [projectId, setProjectId] = useState(1)
  const [tasks, setTasks] = useState<Task[]>([])
  const [report, setReport] = useState<Report>()

  function reload() {
    getTasks().then(setTasks)
    getReport(projectId).then(setReport)
  }

  useEffect(() => {
    reload()
  }, [])

  return (
    <main>
      <h1>TaskManager</h1>
      <label>Проєкт <input type="number" min={1} value={projectId} onChange={(event) => setProjectId(Number(event.target.value))} /></label>
      <p>Відкритих задач: {report?.open}</p>
      <TaskList tasks={tasks.filter((task) => task.projectId == projectId)} onComplete={(id) => {
        completeTask(id)
        reload()
      }} />
    </main>
  )
}
