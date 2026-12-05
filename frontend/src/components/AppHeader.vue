<template>
  <header class="site-header">
    <div class="header-content">
      <div class="brand">
        <span class="brand-icon" aria-hidden="true">↕</span>
        <div>
          <p class="brand-name">Лифт-Сервис</p>
          <p class="brand-caption">Лифтовой участок КГЭУ</p>
        </div>
      </div>
      <nav aria-label="Разделы">
        <RouterLink to="/" class="nav-button">Список</RouterLink>
        <RouterLink to="/new" class="nav-button">Создать заявку</RouterLink>
        <RouterLink to="/login" class="nav-button">Вход</RouterLink>
      </nav>
    </div>
  </header>
</template>
