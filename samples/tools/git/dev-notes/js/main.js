const toggle = document.querySelector('.nav-toggle')
const nav = document.querySelector('.site-nav')

if (toggle && nav) {
  toggle.addEventListener('click', () => {
    const isOpen = nav.classList.toggle('open')
    toggle.setAttribute('aria-expanded', String(isOpen))
  })
}

const filterButtons = document.querySelectorAll('.filter-btn')
const cards = document.querySelectorAll('#articles-list .card')

filterButtons.forEach((btn) => {
  btn.addEventListener('click', () => {
    const topic = btn.dataset.topic
    filterButtons.forEach(item => item.classList.toggle('active', item === btn))
    cards.forEach((card) => {
      const visible = topic === 'all' || card.dataset.topic === topic
      card.hidden = !visible
    })
  })
})
