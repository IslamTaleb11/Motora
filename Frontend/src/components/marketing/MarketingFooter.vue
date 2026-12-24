<template>
  <footer class="site-footer">
    <div class="container colophon">
      <div>
        <RouterLink to="/" class="footer-brand" aria-label="Motora home">Motora</RouterLink>
        <p>Workshop management for the people who keep vehicles moving.</p>
      </div>
      <nav aria-label="Footer navigation">
        <ul>
          <li><a href="#features">Capabilities</a></li>
          <li><a href="#screenshots">Screenshots</a></li>
          <li><a href="#how-it-works">How it works</a></li>
          <li><a href="#pricing">Pricing</a></li>
          <li><RouterLink to="/documentation">Documentation</RouterLink></li>
          <li><RouterLink to="/login">Try Demo</RouterLink></li>
        </ul>
      </nav>
      <p class="footer-year">© {{ currentYear }} Motora</p>
    </div>
  </footer>
</template>

<script setup>
import { currentYearInTimeZone } from '../../utils/dateTime.js'

const currentYear = currentYearInTimeZone()
</script>
