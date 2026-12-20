import { defineCollection } from 'astro:content'
import { glob } from 'astro/loaders'
import { z } from 'astro/zod'

const guides = defineCollection({
  loader: glob({ pattern: '**/*.mdoc', base: './src/content/guides' }),
  schema: z.object({
    title: z.string(),
    summary: z.string(),
    category: z.enum(['architecture', 'performance', 'deployment', 'git-workflow']),
    level: z.enum(['beginner', 'intermediate', 'advanced']),
    author: z.string(),
    publishedAt: z.coerce.date(),
    readingMinutes: z.number().int().min(1).max(60),
    draft: z.boolean().default(false),
    tags: z.array(z.string()).default([]),
  }),
})

const authors = defineCollection({
  loader: glob({ pattern: '**/*.yaml', base: './src/content/authors' }),
  schema: z.object({
    name: z.string(),
    role: z.string(),
    github: z.string().optional(),
    bio: z.string().optional(),
  }),
})

export const collections = { guides, authors }
