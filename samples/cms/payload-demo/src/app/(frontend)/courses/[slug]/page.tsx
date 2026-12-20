import React from 'react'
import { notFound } from 'next/navigation'
import { getPayload } from 'payload'
import config from '@payload-config'
import { CourseLiveView } from './CourseLiveView'

export const dynamic = 'force-dynamic'

export default async function CoursePage({
  params,
  searchParams,
}: {
  params: Promise<{ slug: string }>
  searchParams: Promise<{ draft?: string }>
}) {
  const { slug } = await params
  const { draft } = await searchParams
  const isDraft = draft === 'true'

  const payload = await getPayload({ config })
  const result = await payload.find({
    collection: 'courses',
    where: {
      slug: { equals: slug },
    },
    draft: isDraft,
    depth: 2,
    limit: 1,
  })

  const course = result.docs[0]
  if (!course) {
    notFound()
  }

  return (
    <CourseLiveView
      initialCourse={course}
      serverURL={process.env.NEXT_PUBLIC_SERVER_URL || 'http://localhost:3015'}
      isDraft={isDraft}
    />
  )
}
