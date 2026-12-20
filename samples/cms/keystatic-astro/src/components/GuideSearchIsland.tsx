import React, { useMemo, useState } from 'react'

export interface GuideCardItem {
  slug: string
  title: string
  summary: string
  category: string
  categoryLabel: string
  categoryColor: string
  levelLabel: string
  authorName: string
  readingMinutes: number
  publishedDate: string
  tags: string[]
}

const FILTERS = [
  { key: 'all', label: 'Усі гайди' },
  { key: 'architecture', label: 'Архітектура Git-first' },
  { key: 'performance', label: 'Astro та продуктивність' },
  { key: 'git-workflow', label: 'Редакційний Git-workflow' },
]

export function GuideSearchIsland({ guides }: { guides: GuideCardItem[] }) {
  const [query, setQuery] = useState('')
  const [category, setCategory] = useState('all')

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase()
    return guides.filter((g) => {
      if (category !== 'all' && g.category !== category) return false
      if (!q) return true
      return (
        g.title.toLowerCase().includes(q) ||
        g.summary.toLowerCase().includes(q) ||
        g.tags.some((t) => t.toLowerCase().includes(q))
      )
    })
  }, [guides, query, category])

  return (
    <div>
      <div
        style={{
          background: '#fff',
          border: '1px solid #e2e8f0',
          borderRadius: 12,
          padding: 14,
          marginBottom: 22,
          display: 'flex',
          flexWrap: 'wrap',
          gap: 10,
          alignItems: 'center',
          justifyContent: 'space-between',
        }}
      >
        <input
          type="search"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="Пошук по гайдах і тегах (React Island client:idle)..."
          style={{
            flex: '1 1 280px',
            padding: '9px 14px',
            borderRadius: 8,
            border: '1px solid #cbd5e1',
            fontSize: 14,
            outline: 'none',
          }}
        />
        <div style={{ display: 'flex', flexWrap: 'wrap', gap: 8 }}>
          {FILTERS.map((f) => {
            const active = category === f.key
            return (
              <button
                key={f.key}
                type="button"
                onClick={() => setCategory(f.key)}
                style={{
                  padding: '7px 12px',
                  borderRadius: 8,
                  border: active ? '1px solid #2563eb' : '1px solid #cbd5e1',
                  background: active ? '#eff6ff' : '#fff',
                  color: active ? '#1d4ed8' : '#334155',
                  fontWeight: 600,
                  fontSize: 13,
                  cursor: 'pointer',
                }}
              >
                {f.label}
              </button>
            )
          })}
        </div>
      </div>

      <div
        style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fill, minmax(460px, 1fr))',
          gap: 18,
        }}
      >
        {filtered.map((g) => (
          <a
            key={g.slug}
            href={`/guides/${g.slug}`}
            style={{
              background: '#fff',
              border: '1px solid #e2e8f0',
              borderRadius: 14,
              padding: 20,
              display: 'flex',
              flexDirection: 'column',
              gap: 10,
            }}
          >
            <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
              <span className={`badge ${g.categoryColor}`}>{g.categoryLabel}</span>
              <span className="badge slate">{g.levelLabel}</span>
            </div>
            <h2 style={{ margin: 0, fontSize: 19, lineHeight: 1.3 }}>{g.title}</h2>
            <p style={{ margin: 0, fontSize: 14, color: '#475569' }}>{g.summary}</p>
            <div
              style={{
                marginTop: 'auto',
                paddingTop: 12,
                borderTop: '1px solid #e2e8f0',
                display: 'flex',
                justifyContent: 'space-between',
                fontSize: 12.5,
                color: '#64748b',
              }}
            >
              <span>
                {g.authorName} • {g.publishedDate}
              </span>
              <span>{g.readingMinutes} хв читання</span>
            </div>
          </a>
        ))}
      </div>
    </div>
  )
}
