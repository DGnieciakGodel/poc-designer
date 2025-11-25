import { Link } from '@tanstack/react-router'
import './HomePage.css'

export function HomePage() {
   return (
    <div className="about-page">
      <div className="about-hero">
        <h1>About PoC Designer</h1>
        <p className="about-subtitle">Visual design tool for creating proof-of-concept mockups</p>
      </div>

      <div className="about-content">
        <section className="about-section">
          <h2>What We Do</h2>
          <p>
            PoC Designer is a modern visual design platform that enables you to create, manage,
            and share proof-of-concept designs using the powerful Puck editor. Build interactive
            mockups without writing code, perfect for showcasing ideas and prototypes.
          </p>
        </section>

        <section className="about-section">
          <h2>Key Features</h2>
          <div className="features-grid">
            <div className="feature-card">
              <h3>🎨 Visual Editor</h3>
              <p>Drag-and-drop interface powered by Puck for intuitive design creation.</p>
            </div>
            <div className="feature-card">
              <h3>📁 PoC Management</h3>
              <p>Organize, search, and manage your proof-of-concept designs with pagination.</p>
            </div>
            <div className="feature-card">
              <h3>🔍 Smart Search</h3>
              <p>Quickly find designs by title or description with real-time search.</p>
            </div>
            <div className="feature-card">
              <h3>📋 Quick Actions</h3>
              <p>Duplicate, edit, or delete designs with a single click. Share with your team.</p>
            </div>
            <div className="feature-card">
              <h3>🔐 Secure & Private</h3>
              <p>JWT authentication ensures your designs are protected and only accessible to you.</p>
            </div>
            <div className="feature-card">
              <h3>⚡ Modern Stack</h3>
              <p>Built with React 19, TypeScript, and .NET 10 for fast, reliable performance.</p>
            </div>
          </div>
        </section>

        <section className="about-section about-cta">
          <h2>Ready to Get Started?</h2>
          <p>
            Create your first proof-of-concept design or browse existing PoCs in your collection.
          </p>
          <div className="cta-buttons">
            <Link to="/pocs" className="cta-button primary">
              View My PoCs
            </Link>
            <Link to="/pocs/new" className="cta-button secondary">
              Create New PoC
            </Link>
          </div>
        </section>
      </div>
    </div>
  )
}
