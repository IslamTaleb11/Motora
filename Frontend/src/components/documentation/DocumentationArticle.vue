<template>
  <article class="min-w-0">
    <header class="mb-space-xl border-b border-outline-variant/30 pb-space-xl">
      <span class="inline-flex items-center gap-1.5 rounded-full bg-primary-fixed/40 px-2.5 py-1 text-label-md font-semibold text-primary">
        <span class="material-symbols-outlined text-[15px]">menu_book</span>
        {{ article.category }}
      </span>
      <h1 class="mt-space-md text-headline-xl font-semibold tracking-tight text-on-surface sm:text-[38px] sm:leading-tight">
        {{ article.title }}
      </h1>
      <p class="mt-space-sm max-w-3xl text-body-lg leading-7 text-on-surface-variant">{{ article.description }}</p>
      <div class="mt-space-md flex flex-wrap items-center gap-x-space-md gap-y-space-xs text-label-md text-outline">
        <span class="inline-flex items-center gap-1"><span class="material-symbols-outlined text-[16px]">schedule</span>{{ article.readingTime }} min read</span>
        <span class="hidden h-1 w-1 rounded-full bg-outline-variant sm:block"></span>
        <span>Updated {{ formatDate(article.lastUpdated, article.lastUpdated) }}</span>
        <span v-if="article.isPlaceholder" class="rounded-full bg-surface-container px-2 py-0.5 font-semibold text-secondary">Draft guide</span>
      </div>
    </header>

    <div class="documentation-prose">
      <section v-for="section in article.sections" :key="section.id" class="mb-space-2xl scroll-mt-24">
        <h2 :id="section.id" class="mb-space-md scroll-mt-24 text-headline-lg font-semibold tracking-tight text-on-surface">
          {{ section.title }}
        </h2>
        <template v-for="(block, index) in section.blocks" :key="`${section.id}-${index}`">
          <p v-if="block.type === 'paragraph'" class="my-space-sm text-body-md leading-7 text-on-surface-variant">{{ block.text }}</p>
          <component
            :is="block.ordered ? 'ol' : 'ul'"
            v-else-if="block.type === 'list'"
            class="my-space-md space-y-space-sm pl-6 text-body-md leading-7 text-on-surface-variant"
            :class="block.ordered ? 'list-decimal' : 'list-disc'"
          >
            <li v-for="(item, itemIndex) in block.items" :key="itemIndex">{{ item }}</li>
          </component>
          <DocumentationCallout
            v-else-if="block.type === 'callout'"
            :tone="block.tone"
            :title="block.title"
            :text="block.text"
          />
          <ol v-else-if="block.type === 'steps'" class="relative my-space-lg space-y-0 before:absolute before:bottom-4 before:left-4 before:top-4 before:w-px before:bg-outline-variant/40">
            <DocumentationStep
              v-for="(step, stepIndex) in block.items"
              :key="stepIndex"
              :number="stepIndex + 1"
              :title="step.title"
              :text="step.text"
            />
          </ol>
          <h3 v-else-if="block.type === 'heading'" :id="block.id" class="mb-space-sm mt-space-xl scroll-mt-24 text-headline-md font-semibold text-on-surface">
            {{ block.text }}
          </h3>
          <DocumentationImage
            v-else-if="block.type === 'image'"
            :src="block.src"
            :alt="block.alt"
            :caption="block.caption"
          />
        </template>
      </section>
    </div>
  </article>
</template>

<script setup>
import DocumentationCallout from './DocumentationCallout.vue'
import DocumentationImage from './DocumentationImage.vue'
import DocumentationStep from './DocumentationStep.vue'
import { formatDate } from '../../utils/dateTime.js'

defineProps({
  article: { type: Object, required: true },
})
</script>
