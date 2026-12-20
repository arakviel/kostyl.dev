'use client'

import React from 'react'
import { useLivePreview } from '@payloadcms/live-preview-react'
import type { Course } from '@/payload-types'

const LEVEL_LABELS: Record<string, string> = {
  beginner: 'Початковий (1–2 курс)',
  intermediate: 'Базовий інженерний (3 курс)',
  advanced: 'Поглиблений (4 курс)',
}

type LexicalNode = {
  type?: string
  tag?: string
  text?: string
  format?: number
  listType?: string
  children?: LexicalNode[]
  fields?: Record<string, unknown>
}

function renderInline(nodes?: LexicalNode[]): React.ReactNode {
  if (!Array.isArray(nodes)) return null
  return nodes.map((node, i) => {
    if (node.type === 'text') {
      let el: React.ReactNode = node.text ?? ''
      const fmt = node.format ?? 0
      if (fmt & 16) el = <code key={`c-${i}`}>{el}</code>
      if (fmt & 1) el = <strong key={`b-${i}`}>{el}</strong>
      if (fmt & 2) el = <em key={`i-${i}`}>{el}</em>
      return <React.Fragment key={i}>{el}</React.Fragment>
    }
    if (node.children) {
      return <React.Fragment key={i}>{renderInline(node.children)}</React.Fragment>
    }
    return null
  })
}

function renderLexical(content: Course['content']): React.ReactNode {
  const root = (content as { root?: { children?: LexicalNode[] } } | null)?.root
  if (!root?.children) return null

  return root.children.map((node, idx) => {
    if (node.type === 'heading') {
      const Tag = (node.tag === 'h2' || node.tag === 'h3' ? node.tag : 'h3') as 'h2' | 'h3'
      return <Tag key={idx}>{renderInline(node.children)}</Tag>
    }
    if (node.type === 'paragraph') {
      return <p key={idx}>{renderInline(node.children)}</p>
    }
    if (node.type === 'list') {
      const Tag = node.listType === 'number' ? 'ol' : 'ul'
      return (
        <Tag key={idx}>
          {(node.children || []).map((li, j) => (
            <li key={j}>{renderInline(li.children)}</li>
          ))}
        </Tag>
      )
    }
    if (node.type === 'block' && node.fields) {
      const f = node.fields
      if (f.blockType === 'callout') {
        return (
          <div key={idx} className={`callout ${String(f.tone || 'info')}`}>
            <div className="callout-title">{String(f.heading || '')}</div>
            <div>{String(f.body || '')}</div>
          </div>
        )
      }
      if (f.blockType === 'codeSnippet') {
        return (
          <div key={idx} className="code-box">
            {f.filename ? <div className="code-box-hdr">{String(f.filename)}</div> : null}
            <pre>
              <code>{String(f.code || '')}</code>
            </pre>
          </div>
        )
      }
    }
    return null
  })
}

export function CourseLiveView({
  initialCourse,
  serverURL,
  isDraft,
}: {
  initialCourse: Course
  serverURL: string
  isDraft: boolean
}) {
  const { data } = useLivePreview<Course>({
    initialData: initialCourse,
    serverURL,
    depth: 2,
  })

  const category =
    typeof data.category === 'object' && data.category !== null ? data.category : null
  const instructor =
    typeof data.instructor === 'object' && data.instructor !== null ? data.instructor : null
  const cover = typeof data.cover === 'object' && data.cover !== null ? data.cover : null

  return (
    <article className="course-wrap">
      <div className="course-hero">
        <div className="badges">
          {category ? (
            <span className={`badge ${category.accentColor || 'blue'}`}>{category.title}</span>
          ) : null}
          <span className="badge slate">{LEVEL_LABELS[data.level] || data.level}</span>
          {isDraft ? <span className="preview-pill">Live Preview (чернетка)</span> : null}
        </div>
        <h1>{data.title}</h1>
        <p className="summary">{data.summary}</p>
        {cover?.url ? (
          <img
            src={cover.url}
            alt={cover.alt || data.title}
            style={{
              width: '100%',
              maxHeight: 240,
              objectFit: 'cover',
              borderRadius: 12,
              marginBottom: 16,
              border: '1px solid #e2e8f0',
            }}
          />
        ) : null}
        <div className="stats-row">
          <div className="stat-chip">
            Кредити: <strong>{data.credits} ЄКТС</strong>
          </div>
          <div className="stat-chip">
            Годин за модулями: <strong>{data.estimatedHours || 0} год.</strong>
          </div>
          {instructor ? (
            <div className="stat-chip">
              Викладач: <strong>{instructor.fullName}</strong>
            </div>
          ) : null}
        </div>
      </div>

      {data.content ? (
        <section className="section-card">
          <h2>Зміст дисципліни</h2>
          {renderLexical(data.content)}
        </section>
      ) : null}

      {Array.isArray(data.layout)
        ? data.layout.map((block, index) => {
            if (block.blockType === 'curriculumModules') {
              return (
                <section key={block.id || index} className="section-card">
                  <h2>{block.sectionTitle}</h2>
                  {(block.modules || []).map((mod, mIdx) => (
                    <div key={mod.id || mIdx} className="module-item">
                      <div className="module-head">
                        <span>
                          Модуль {mIdx + 1}. {mod.title}
                        </span>
                        <span className="badge blue">{mod.hours} год.</span>
                      </div>
                      {mod.outcome ? <p className="module-outcome">{mod.outcome}</p> : null}
                    </div>
                  ))}
                </section>
              )
            }
            if (block.blockType === 'callout') {
              return (
                <div key={block.id || index} className={`callout ${block.tone || 'info'}`}>
                  <div className="callout-title">{block.heading}</div>
                  <div>{block.body}</div>
                </div>
              )
            }
            if (block.blockType === 'faqSection') {
              return (
                <section key={block.id || index} className="section-card">
                  <h2>{block.heading}</h2>
                  {(block.items || []).map((item, fIdx) => (
                    <div key={item.id || fIdx} className="faq-item">
                      <div className="faq-q">{item.question}</div>
                      <p className="faq-a">{item.answer}</p>
                    </div>
                  ))}
                </section>
              )
            }
            return null
          })
        : null}
    </article>
  )
}
