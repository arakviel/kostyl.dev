import { factories } from '@strapi/strapi';

export default factories.createCoreController('api::article.article', ({ strapi }) => ({
  async findBySlug(ctx) {
    const { slug } = ctx.params;
    const locale = typeof ctx.query.locale === 'string' ? ctx.query.locale : 'uk';

    const article = await strapi.documents('api::article.article').findFirst({
      filters: { slug },
      locale,
      status: 'published',
      populate: {
        category: { fields: ['name', 'slug'] },
        cover: { fields: ['url', 'alternativeText', 'width', 'height'] },
        seo: true,
        pageBlocks: {
          on: {
            'sections.hero-banner': true,
            'sections.code-callout': true,
            'sections.feature-grid': { populate: { items: true } },
          },
        },
      },
    });

    if (!article) {
      return ctx.notFound(`Статтю зі slug "${slug}" не знайдено`);
    }

    const sanitized = await this.sanitizeOutput(article, ctx);
    return this.transformResponse(sanitized);
  },
}));
