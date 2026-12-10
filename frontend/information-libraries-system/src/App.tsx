import { useEffect, useMemo, useState } from 'react'
import './css/styles.css'
import './css/styles_screen_sizes.css'
import './App.css'

type Genre = { id?: number; title?: string; name?: string }
type Author = {
  id?: number
  firstName?: string
  first_name?: string
  name?: string
  lastName?: string
  last_name?: string
  surname?: string
  patronymic?: string
  middleName?: string
}
type Literature = {
  id?: number
  title?: string
  name?: string
  author?: Author | string
  authors?: Author[]
  genres?: (Genre | string)[]
  genre?: Genre | Genre[]
  createdAt?: string
  created_at?: string
  publicationDate?: string
  year?: number
}

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, '') ?? ''

function getAuthorName(author: Author | string | undefined) {
  if (!author) return 'Автор не вказаний'
  if (typeof author === 'string') return author
  const first = author.firstName ?? author.first_name ?? author.name ?? ''
  const last = author.lastName ?? author.last_name ?? author.surname ?? ''
  const patronymic = author.patronymic ?? author.middleName ?? ''
  return [first, last, patronymic].filter(Boolean).join(' ').trim() || 'Автор не вказаний'
}

function getGenres(literature: Literature) {
  const source = literature.genres ?? literature.genre
  if (Array.isArray(source)) return source
  return source ? [source] : []
}

function genreName(genre: Genre | string) {
  if (typeof genre === 'string') return genre
  return genre.title ?? genre.name ?? String(genre.id ?? '')
}

function getTitle(literature: Literature) {
  return literature.title ?? literature.name ?? 'Без назви'
}

function getCreatedDate(literature: Literature) {
  return literature.createdAt ?? literature.created_at ?? literature.publicationDate ?? (literature.year ? String(literature.year) : 'Невідомо')
}

function App() {
  const [isDarkTheme, setIsDarkTheme] = useState(() => localStorage.getItem('theme') === 'dark')
  const [literatures, setLiteratures] = useState<Literature[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [query, setQuery] = useState('')
  const [title, setTitle] = useState('')
  const [author, setAuthor] = useState('')
  const [genre, setGenre] = useState('')
  const [yearFrom, setYearFrom] = useState('')
  const [yearTo, setYearTo] = useState('')

  useEffect(() => {
    document.documentElement.dataset.theme = isDarkTheme ? 'dark' : 'light'
  }, [isDarkTheme])

  useEffect(() => {
    const controller = new AbortController()

    async function loadLiteratures() {
      setLoading(true)
      setError('')
      try {
        const response = await fetch(`${apiBaseUrl}/api/literature`, { signal: controller.signal })
        if (!response.ok) throw new Error(`Сервер повернув помилку ${response.status}`)
        const data: unknown = await response.json()
        const list = Array.isArray(data) ? data : (data as { $values?: unknown[] }).$values
        setLiteratures(Array.isArray(list) ? (list as Literature[]) : [])
      } catch (caught) {
        if (!controller.signal.aborted) {
          setError(caught instanceof Error ? caught.message : 'Не вдалося отримати дані')
        }
      } finally {
        if (!controller.signal.aborted) setLoading(false)
      }
    }

    void loadLiteratures()
    return () => controller.abort()
  }, [])

  const genreOptions = useMemo(
    () => Array.from(new Set(literatures.flatMap((item) => getGenres(item).map(genreName)).filter(Boolean))).sort(),
    [literatures],
  )

  const filteredLiteratures = useMemo(() => literatures.filter((item) => {
    const titleValue = getTitle(item).toLowerCase()
    const authors = item.authors?.length
      ? item.authors.map(getAuthorName).join(' ')
      : getAuthorName(item.author)
    const genres = getGenres(item).map(genreName).join(' ')
    const date = getCreatedDate(item)
    const year = Number(String(date).match(/\d{4}/)?.[0] ?? item.year ?? 0)
    const matchesQuery = !query || [titleValue, authors, genres].join(' ').toLowerCase().includes(query.toLowerCase())

    return matchesQuery
      && (!title || titleValue.includes(title.toLowerCase()))
      && (!author || authors.toLowerCase().includes(author.toLowerCase()))
      && (!genre || getGenres(item).some((itemGenre) => genreName(itemGenre) === genre))
      && (!yearFrom || year >= Number(yearFrom))
      && (!yearTo || year <= Number(yearTo))
  }), [literatures, query, title, author, genre, yearFrom, yearTo])

  function toggleTheme() {
    const dark = !isDarkTheme
    setIsDarkTheme(dark)
    localStorage.setItem('theme', dark ? 'dark' : 'light')
  }

  function clearFilters() {
    setQuery('')
    setTitle('')
    setAuthor('')
    setGenre('')
    setYearFrom('')
    setYearTo('')
  }

  return (
    <>
      <header>
        <a className="brand" href="/"><h1>Інформаційна система бібліотек</h1></a>
        <nav aria-label="Головна навігація">
          <a href="/">Головна</a>
          <a href="/src/html/about_project.html">Про проєкт</a>
          <a href="/src/html/contacts.html">Контакти</a>
        </nav>
        <button className="theme-toggle" type="button" aria-pressed={isDarkTheme} onClick={toggleTheme}>
          {isDarkTheme ? 'Світла тема' : 'Темна тема'}
        </button>
      </header>

      <section className="search-section" aria-labelledby="search-title">
        <h2 id="search-title">Пошук літератури</h2>
        <input type="search" aria-label="Введіть ключові слова для пошуку" value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Введіть ключові слова для пошуку" />
        <details className="advanced-filter">
          <summary>Детальний пошук</summary>
          <label htmlFor="title">Назва</label>
          <input type="search" id="title" value={title} onChange={(event) => setTitle(event.target.value)} placeholder="Введіть назву" />
          <label htmlFor="author">Автор</label>
          <input type="search" id="author" value={author} onChange={(event) => setAuthor(event.target.value)} placeholder="Введіть автора" />
          <fieldset>
            <legend>Рік публікації</legend>
            <label htmlFor="year-from">Від</label>
            <input type="number" id="year-from" value={yearFrom} onChange={(event) => setYearFrom(event.target.value)} min="0" step="1" />
            <label htmlFor="year-to">До</label>
            <input type="number" id="year-to" value={yearTo} onChange={(event) => setYearTo(event.target.value)} min="0" step="1" />
          </fieldset>
          <label htmlFor="genre">Жанр</label>
          <select id="genre" value={genre} onChange={(event) => setGenre(event.target.value)}>
            <option value="">Усі жанри</option>
            {genreOptions.map((option) => <option key={option} value={option}>{option}</option>)}
          </select>
          <button type="button" className="clear-button" onClick={clearFilters}>Скинути фільтри</button>
        </details>
      </section>

      <main>
        {loading && <p className="status-message" role="status">Завантаження літератури...</p>}
        {!loading && error && <p className="status-message error" role="alert">Помилка: {error}. Перевірте адресу API та чи запущений backend.</p>}
        {!loading && !error && filteredLiteratures.length === 0 && <p className="status-message">Літературу за вибраними фільтрами не знайдено.</p>}
        <div className="container literature-grid">
          {filteredLiteratures.map((item, index) => {
            const itemId = item.id ?? index
            const authors = item.authors?.length ? item.authors.map(getAuthorName).join(', ') : getAuthorName(item.author)
            return (
              <article className="card literature-card" key={itemId}>
                <a className="literature-link" href={`/src/html/item.html?id=${encodeURIComponent(String(itemId))}`}>
                  <h2>{getTitle(item)}</h2>
                  <p><strong>Автор:</strong> {authors}</p>
                  <div className="tags">
                    {getGenres(item).map((itemGenre, genreIndex) => (
                      <span className="tag" key={`${genreName(itemGenre)}-${genreIndex}`}>{genreName(itemGenre)}</span>
                    ))}
                  </div>
                  <p><strong>Дата створення:</strong> {getCreatedDate(item)}</p>
                </a>
              </article>
            )
          })}
        </div>
      </main>
      <footer>
        <p>&copy; 2026 Курсовий проєкт Інформаційна система бібліотек. Всі права захищені.</p>
      </footer>
    </>
  )
}

export default App

