export interface CourseSummary {
  id: string
  slug: string
  title: string
  summary: string
  credits: number
  is_free: boolean
  price_uah?: number | null
  level?: { value: string; label: string } | string
  cover_image?: { url: string; permalink?: string } | null
  categories?: Array<{ slug: string; title: string }>
}

export interface BardNode {
  type: string
  text?: string
  attrs?: Record<string, any>
  content?: BardNode[]
  note_text?: string
  tone?: string
  code?: string
  language?: string
}

export interface CourseDetail extends CourseSummary {
  content: BardNode[]
}

export interface FetchMetrics {
  endpoint: string
  mode: 'REST' | 'GraphQL'
  status: number
  latencyMs: number
  bytes: number
}

const API_BASE = 'http://127.0.0.1:8091'

export function resolveAssetUrl(url?: string | null): string {
  if (!url) return ''
  if (url.startsWith('http://') || url.startsWith('https://')) return url
  return `${API_BASE}${url.startsWith('/') ? '' : '/'}${url}`
}

export async function fetchCoursesRest(level?: string): Promise<{
  courses: CourseSummary[]
  metrics: FetchMetrics
}> {
  const params = new URLSearchParams({
    sort: 'title',
    'filter[site:is]': 'default',
  })
  if (level && level !== 'all') {
    params.set('filter[level:is]', level)
  }

  const endpoint = `/api/collections/courses/entries?${params.toString()}`
  const t0 = performance.now()
  const res = await fetch(`${API_BASE}${endpoint}`)
  const raw = await res.text()
  const latencyMs = Math.round(performance.now() - t0)

  if (!res.ok) {
    throw new Error(`Statamic REST API error: HTTP ${res.status}`)
  }

  const json = JSON.parse(raw)
  return {
    courses: json.data ?? [],
    metrics: {
      endpoint,
      mode: 'REST',
      status: res.status,
      latencyMs,
      bytes: new TextEncoder().encode(raw).length,
    },
  }
}

export async function fetchCoursesGraphQL(): Promise<{
  courses: CourseSummary[]
  metrics: FetchMetrics
}> {
  const query = `
    query CoursesCatalog {
      entries(collection: "courses", site: "default", sort: "title") {
        data {
          id
          slug
          title
          ... on Entry_Courses_Course {
            summary
            credits
            is_free
            price_uah
            level { value label }
            cover_image { url }
            categories { slug title }
          }
        }
      }
    }
  `

  const endpoint = '/graphql'
  const t0 = performance.now()
  const res = await fetch(`${API_BASE}${endpoint}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ query }),
  })
  const raw = await res.text()
  const latencyMs = Math.round(performance.now() - t0)

  if (!res.ok) {
    throw new Error(`Statamic GraphQL error: HTTP ${res.status}`)
  }

  const json = JSON.parse(raw)
  return {
    courses: json.data?.entries?.data ?? [],
    metrics: {
      endpoint,
      mode: 'GraphQL',
      status: res.status,
      latencyMs,
      bytes: new TextEncoder().encode(raw).length,
    },
  }
}

export async function fetchCourseBySlug(slug: string): Promise<{
  course: CourseDetail | null
  metrics: FetchMetrics
}> {
  const endpoint = `/api/collections/courses/entries?filter[slug:is]=${encodeURIComponent(slug)}&filter[site:is]=default`
  const t0 = performance.now()
  const res = await fetch(`${API_BASE}${endpoint}`)
  const raw = await res.text()
  const latencyMs = Math.round(performance.now() - t0)

  if (!res.ok) {
    throw new Error(`HTTP ${res.status}`)
  }

  const json = JSON.parse(raw)
  return {
    course: json.data?.[0] ?? null,
    metrics: {
      endpoint,
      mode: 'REST',
      status: res.status,
      latencyMs,
      bytes: new TextEncoder().encode(raw).length,
    },
  }
}
