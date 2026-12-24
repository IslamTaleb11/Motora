import { articleContent } from './articles/index.js'
import { documentationCategories, documentationLastUpdated } from './navigation.js'

export const documentationArticles = documentationCategories.flatMap((category) => (
  category.articles.map((metadata) => {
    const id = `${category.slug}/${metadata.slug}`
    const content = articleContent[id]

    return {
      ...metadata,
      id,
      category: category.title,
      categorySlug: category.slug,
      path: `/documentation/${id}`,
      lastUpdated: documentationLastUpdated,
      isPlaceholder: !content,
      sections: content?.sections || [
        {
          id: 'guide-in-progress',
          title: 'Guide in progress',
          blocks: [
            { type: 'paragraph', text: 'TODO: This guide is planned, but its detailed instructions have not yet been verified against the current Motora workflow.' },
            { type: 'callout', tone: 'info', title: 'Content pending verification', text: 'This placeholder will be replaced with step-by-step guidance when the relevant product behavior is confirmed.' },
          ],
        },
      ],
      related: content?.related || [],
    }
  })
))

export function getDocumentationArticle(categorySlug, articleSlug) {
  return documentationArticles.find((article) => (
    article.categorySlug === categorySlug && article.slug === articleSlug
  )) || null
}

export function getArticleSearchText(article) {
  const values = []
  const collect = (value) => {
    if (typeof value === 'string') {
      values.push(value)
    } else if (Array.isArray(value)) {
      value.forEach(collect)
    } else if (value && typeof value === 'object') {
      Object.values(value).forEach(collect)
    }
  }

  collect(article.sections)
  return [article.title, article.description, article.category, ...values].join(' ').toLocaleLowerCase()
}

export { documentationCategories }
