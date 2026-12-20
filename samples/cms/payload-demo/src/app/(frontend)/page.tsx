import React from 'react'
import Link from 'next/link'
import { getPayload } from 'payload'
import config from '@payload-config'

export const dynamic = 'force-dynamic'

const LEVEL_LABELS: Record<string, string> = {
  beginner: 'Початковий',
  intermediate: 'Базовий інженерний',
  advanced: 'Поглиблений',
}

export default async function HomePage() {
  const payload = await getPayload({ config })

  const [settings, coursesRes] = await Promise.all([
    payload.findGlobal({ slug: 'site-settings' }),
    payload.find({
      collection: 'courses',
      where: {
        _status: { equals: 'published' },
      },
      depth: 2,
      sort: '-updatedAt',
    }),
  ])

  return (
    <main className="container">
      <section className="hero">
        <h1>{settings.siteName}</h1>
        <p>{settings.tagline}</p>
      </section>

      <section className="grid">
        {coursesRes.docs.map((course) => {
          const category =
            typeof course.category === 'object' && course.category !== null
              ? course.category
              : null
          const cover =
            typeof course.cover === 'object' && course.cover !== null ? course.cover : null
          const accent = category?.accentColor || 'blue'

          return (
            <Link key={course.id} href={`/courses/${course.slug}`} className="card">
              {cover?.url ? (
                <img src={cover.url} alt={cover.alt || course.title} className="card-img" />
              ) : null}
              <div className="card-body">
                <div className="badges">
                  {category ? <span className={`badge ${accent}`}>{category.title}</span> : null}
                  <span className="badge slate">
                    {LEVEL_LABELS[course.level] || course.level}
                  </span>
                </div>
                <h2>{course.title}</h2>
                <p>{course.summary}</p>
                <div className="card-meta">
                  <span>{course.credits} кредити ЄКТС</span>
                  <span>{course.estimatedHours || 0} ауд. год.</span>
                </div>
              </div>
            </Link>
          )
        })}
      </section>
    </main>
  )
}
