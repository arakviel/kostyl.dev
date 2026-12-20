import React from 'react'
import Link from 'next/link'
import { getPayload } from 'payload'
import config from '@payload-config'
import './styles.css'

export const metadata = {
  title: 'Портал курсів — Payload CMS 3 + Next.js 16',
  description: 'Демо-стенд каталогу навчальних дисциплін на Payload CMS 3 + Next.js 16 + PostgreSQL 16',
}

export default async function FrontendLayout({ children }: { children: React.ReactNode }) {
  const payload = await getPayload({ config })
  const settings = await payload.findGlobal({ slug: 'site-settings' })

  return (
    <html lang="uk">
      <body>
        <header className="topbar">
          <Link href="/" className="brand">
            <span className="brand-dot" />
            <span>{settings.siteName || 'Портал курсів ІТ-коледжу'}</span>
          </Link>
          <nav className="nav-links">
            <span>{settings.academicYear || '2026/2027'} н.р.</span>
            <Link href="/admin" className="btn-admin">
              Payload Admin
            </Link>
          </nav>
        </header>
        {settings.announcementBanner ? (
          <div className="banner">{settings.announcementBanner}</div>
        ) : null}
        {children}
      </body>
    </html>
  )
}
