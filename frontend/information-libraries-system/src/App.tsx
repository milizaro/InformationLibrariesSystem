import { useState } from 'react'
import './css/styles.css'
import './css/styles_screen_sizes.css'
import './App.css'

function App() {
  const [count, setCount] = useState(0)
  const [isDarkTheme, setIsDarkTheme] = useState(false)

  return (
    <>
      <header>
      <h1>Інформаційна система бібліотек</h1>
      <button className="theme-toggle" type="button" aria-pressed="false" onClick={() => setIsDarkTheme(!isDarkTheme)}>
        {isDarkTheme ? "Світла тема" : "Темна тема"}
      </button>
    </header>

    <section className="search-section" aria-labelledby="search-title">
      <h2 id="search-title">Пошук літератури</h2>
      <input type="search" id="detailed-search" name="query" placeholder="Введіть ключові слова для пошуку" />
      <details className="advanced-filter">
      <summary>Детальний пошук</summary>

        <label htmlFor="title">Назва</label>
        <input type="search" id="title" name="title" placeholder="Введіть назву" />

        <label htmlFor="author">Автор</label>
        <input type="search" id="author" name="author" placeholder="Введіть автора" />

        <fieldset>
          <legend>Рік публікації</legend>
          <label htmlFor="year-from">Від</label>
          <input type="number" id="year-from" name="yearFrom" min="0" step="1" placeholder="1900" />

          <label htmlFor="year-to">До</label>
          <input type="number" id="year-to" name="yearTo" min="0" step="1" placeholder="2026" />
        </fieldset>

        <div>
                <label htmlFor="category">Категорія</label>
                <select id="category">
                    <option value="">Усі категорії</option>
                    <option value="education">Освіта</option>
                    <option value="encyclopedias">Енциклопедії</option>
                    <option value="comics">Комікси</option>
                    <option value="manga">Манґа</option>
                    <option value="manhua">Манхуа</option>
                </select>
            </div>

        <button type="submit">Шукати</button>

      </details>
    </section>

    <main>
      <div className = "container">
        <div className="card">
          <h2>Про систему</h2>
          <p>Ця система призначена для управління інформацією про бібліотеки та їх ресурси.</p>
        </div>
        <div className="card">
          <h2>Про систему</h2>
          <p>Ця система призначена для управління інформацією про бібліотеки та їх ресурси.</p>
        </div>
        <div className="card">
          <h2>Про систему</h2>
          <p>Ця система призначена для управління інформацією про бібліотеки та їх ресурси.</p>
        </div>
        <div className="card">
          <h2>Про систему</h2>
          <p>Ця система призначена для управління інформацією про бібліотеки та їх ресурси.</p>
        </div>
        <div className="card">
          <h2>Про систему</h2>
          <p>Ця система призначена для управління інформацією про бібліотеки та їх ресурси.</p>
        </div>
        <div className="card">
          <h2>Автор</h2>
          <p>Ім'я автора: Іван Іваненко</p>
          <p>Контактна інформація:</p>    
        </div>        
      </div>
    </main>
    <footer>
    <p>&copy; 2026 Курсовий проєкт Інформаційна система бібліотек. Всі права захищені.</p>
  </footer>
    </>
  )
}

export default App
