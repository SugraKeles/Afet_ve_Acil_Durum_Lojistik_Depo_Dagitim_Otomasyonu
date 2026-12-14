/** @type {import('tailwindcss').Config} */
export default {
  content: [
    './index.html',
    './src/**/*.{js,ts,jsx,tsx}'
  ],
  theme: {
    extend: {
      colors: {
        crisis: {
          bg: '#0F172A',
          surface: '#1E293B',
          border: '#334155',
          critical: '#EF4444',
          high: '#F97316',
          success: '#10B981',
          accent: '#3B82F6'
        }
      }
    }
  },
  plugins: []
};
