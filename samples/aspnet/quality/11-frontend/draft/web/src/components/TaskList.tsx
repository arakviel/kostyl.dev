import type { Task } from '../api/client'

type Props = { tasks: Task[], onComplete: (id: number) => void }

export function TaskList({ tasks, onComplete }: Props) {
  return (
    <ul>
      {tasks.map((task) => (
        <li>
          <span>{task.title}</span>
          {!task.isDone && <div onClick={() => onComplete(task.id)}>Готово</div>}
        </li>
      ))}
    </ul>
  )
}
