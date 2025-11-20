import './AboutPage.css'

export function AboutPage() {
  return (
    <div className="about-page">
      <div className="about-hero">
        <h1>About AttendanceReport</h1>
        <p className="about-subtitle">Streamlined attendance tracking and reporting</p>
      </div>

      <div className="about-content">
        <section className="about-section">
          <h2>What We Do</h2>
          <p>
            AttendanceReport is a modern attendance management system designed to help organizations
            track and manage employee or participant attendance efficiently. Our intuitive interface
            makes it easy to create, manage, and generate attendance reports.
          </p>
        </section>

        <section className="about-section">
          <h2>Key Features</h2>
          <div className="features-grid">
            <div className="feature-card">
              <h3>📊 User Management</h3>
              <p>Create and manage user profiles with email verification and data validation.</p>
            </div>
            <div className="feature-card">
              <h3>📋 Attendance Tracking</h3>
              <p>Track attendance records with detailed activity logs and participation metrics.</p>
            </div>
            <div className="feature-card">
              <h3>📈 Advanced Reporting</h3>
              <p>Generate comprehensive reports with attendance summaries and meeting analytics.</p>
            </div>
            <div className="feature-card">
              <h3>⚡ Performance Optimized</h3>
              <p>Built with modern technologies for fast, responsive performance across devices.</p>
            </div>
          </div>
        </section>

        <section className="about-section">
          <h2>Our Mission</h2>
          <p>
            We aim to simplify attendance management for organizations of all sizes. By providing
            a clean, intuitive interface backed by powerful features, we enable teams to focus on
            what matters most—people and productivity.
          </p>
        </section>

        <section className="about-section about-cta">
          <h2>Ready to Get Started?</h2>
          <p>
            Head over to the Users page to start managing your user database and attendance records.
          </p>
          <button className="cta-button">Explore Users</button>
        </section>
      </div>
    </div>
  )
}
