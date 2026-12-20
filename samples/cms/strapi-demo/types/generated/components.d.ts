import type { Schema, Struct } from '@strapi/strapi';

export interface SectionsCodeCallout extends Struct.ComponentSchema {
  collectionName: 'components_sections_code_callouts';
  info: {
    displayName: '\u0411\u043B\u043E\u043A \u043A\u043E\u0434\u0443 / Callout';
    icon: 'code';
  };
  attributes: {
    language: Schema.Attribute.String & Schema.Attribute.DefaultTo<'ts'>;
    snippet: Schema.Attribute.Text & Schema.Attribute.Required;
    title: Schema.Attribute.String & Schema.Attribute.Required;
    tone: Schema.Attribute.Enumeration<['info', 'tip', 'warning']> &
      Schema.Attribute.DefaultTo<'info'>;
  };
}

export interface SectionsFeatureGrid extends Struct.ComponentSchema {
  collectionName: 'components_sections_feature_grids';
  info: {
    displayName: '\u0421\u0456\u0442\u043A\u0430 \u043C\u043E\u0436\u043B\u0438\u0432\u043E\u0441\u0442\u0435\u0439';
    icon: 'grid';
  };
  attributes: {
    items: Schema.Attribute.Component<'shared.feature-item', true>;
    sectionTitle: Schema.Attribute.String & Schema.Attribute.Required;
  };
}

export interface SectionsHeroBanner extends Struct.ComponentSchema {
  collectionName: 'components_sections_hero_banners';
  info: {
    displayName: 'Hero-\u0431\u0430\u043D\u0435\u0440';
    icon: 'landscape';
  };
  attributes: {
    ctaLabel: Schema.Attribute.String;
    ctaUrl: Schema.Attribute.String;
    eyebrow: Schema.Attribute.String;
    heading: Schema.Attribute.String & Schema.Attribute.Required;
    subheading: Schema.Attribute.Text;
  };
}

export interface SharedFeatureItem extends Struct.ComponentSchema {
  collectionName: 'components_shared_feature_items';
  info: {
    displayName: '\u041A\u0430\u0440\u0442\u043A\u0430 \u043F\u0435\u0440\u0435\u0432\u0430\u0433\u0438';
    icon: 'bulletList';
  };
  attributes: {
    badge: Schema.Attribute.String;
    description: Schema.Attribute.Text;
    title: Schema.Attribute.String & Schema.Attribute.Required;
  };
}

export interface SharedSeo extends Struct.ComponentSchema {
  collectionName: 'components_shared_seos';
  info: {
    displayName: 'SEO-\u043C\u0435\u0442\u0430\u0434\u0430\u043D\u0456';
    icon: 'search';
  };
  attributes: {
    metaDescription: Schema.Attribute.Text &
      Schema.Attribute.SetMinMaxLength<{
        maxLength: 160;
      }>;
    metaTitle: Schema.Attribute.String &
      Schema.Attribute.Required &
      Schema.Attribute.SetMinMaxLength<{
        maxLength: 70;
      }>;
    ogImage: Schema.Attribute.Media<'images'>;
  };
}

declare module '@strapi/strapi' {
  export namespace Public {
    export interface ComponentSchemas {
      'sections.code-callout': SectionsCodeCallout;
      'sections.feature-grid': SectionsFeatureGrid;
      'sections.hero-banner': SectionsHeroBanner;
      'shared.feature-item': SharedFeatureItem;
      'shared.seo': SharedSeo;
    }
  }
}
