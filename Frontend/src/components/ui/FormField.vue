<template>
  <div>
    <label
      v-if="label"
      :for="id"
      class="block text-label-lg text-on-surface mb-1.5 font-medium"
    >
      {{ label }} <span v-if="required" class="text-error">*</span>
    </label>
    <div class="relative">
      <span
        v-if="icon"
        class="material-symbols-outlined absolute left-3 top-1/2 -translate-y-1/2 text-on-surface-variant text-[18px] pointer-events-none"
        >{{ icon }}</span
      >
      <input
        :id="id"
        :type="type"
        :name="name || id"
        :placeholder="placeholder"
        :required="required"
        :value="modelValue"
        :autocomplete="autocomplete"
        @input="$emit('update:modelValue', $event.target.value)"
        class="h-10 w-full rounded-lg border border-outline-variant/40 bg-surface-container-low px-3 text-body-md text-on-surface outline-none transition-colors placeholder:text-secondary focus:border-primary/50 focus:bg-surface-container-lowest focus:ring-2 focus:ring-primary/15"
        :class="{ 'pl-10': icon, 'font-mono': mono }"
      />
    </div>
    <p v-if="error" class="text-body-sm text-error mt-1">{{ error }}</p>
  </div>
</template>

<script setup>
defineProps({
  id: { type: String, required: true },
  label: { type: String, default: '' },
  icon: { type: String, default: '' },
  type: { type: String, default: 'text' },
  name: { type: String, default: '' },
  placeholder: { type: String, default: '' },
  required: { type: Boolean, default: false },
  modelValue: { type: [String, Number], default: '' },
  autocomplete: { type: String, default: '' },
  mono: { type: Boolean, default: false },
  error: { type: String, default: '' },
})

defineEmits(['update:modelValue'])
</script>
