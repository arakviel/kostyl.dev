import { useCallback, useEffect, useState } from "react";
import { completeTask, getReport, getTasks, type Report, type Task } from "./api/client";
import { TaskList } from "./components/TaskList";

export function App() {
  const [projectId, setProjectId] = useState(1);
  const [tasks, setTasks] = useState<Task[]>([]);
  const [report, setReport] = useState<Report>();
  const [error, setError] = useState<string>();
  // зміна version означає: прочитати дані з сервера ще раз
  const [version, setVersion] = useState(0);

  const fail = useCallback((reason: unknown) => setError(String(reason)), []);

  // залежність projectId: після зміни проєкту звіт читається знову
  useEffect(() => {
    Promise.all([getTasks(), getReport(projectId)])
      .then(([loadedTasks, loadedReport]) => {
        setTasks(loadedTasks);
        setReport(loadedReport);
      })
      .catch(fail);
  }, [projectId, version, fail]);

  async function complete(id: number) {
    // спершу сервер завершує задачу, і лише потім список читають знову
    await completeTask(id);
    setVersion((current) => current + 1);
  }

  return (
    <main>
      <h1>TaskManager</h1>
      {error && <p role="alert">{error}</p>}
      <label>
        Проєкт{" "}
        <input
          type="number"
          min={1}
          value={projectId}
          onChange={(event) => setProjectId(Number(event.target.value))}
        />
      </label>
      <p>Відкритих задач: {report?.open}</p>
      <TaskList
        tasks={tasks.filter((task) => task.projectId === projectId)}
        onComplete={(id) => {
          complete(id).catch(fail);
        }}
      />
    </main>
  );
}
