<script setup lang="ts">
  import { NConfigProvider, NGlobalStyle, darkTheme } from 'naive-ui';
</script>

<template>
  <n-config-provider :theme="darkTheme">
    <n-global-style />
    <header>
    </header>

    <main>
      <RouterView />
    </main>
  </n-config-provider>
</template>


<style>
  #app {
    width: 96%;
    margin: 0 auto;
    padding: 2vw;
    font-weight: normal;
  }

</style>
