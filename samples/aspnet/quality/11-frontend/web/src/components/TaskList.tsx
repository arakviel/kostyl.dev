import type { Task } from "../api/client";

type Props = { tasks: Task[]; onComplete: (id: number) => void };

export function TaskList({ tasks, onComplete }: Props) {
  return (
    <ul>
      {tasks.map((task) => (
        // key прив'язує елемент списку до задачі
        <li key={task.id}>
          <span>{task.title}</span>
          {!task.isDone && (
            // кнопка працює з клавіатури без додаткового коду
            <button type="button" onClick={() => onComplete(task.id)}>
              Готово
            </button>
          )}
        </li>
      ))}
    </ul>
  );
}
