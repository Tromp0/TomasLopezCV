/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    require('path').join(__dirname, './Components/**/*.razor'),
  ],
  theme: {
    extend: {
      colors: {
        canvas:  '#0A0A0A',
        surface: '#141414',
        body:    '#EDEDED',
        muted:   '#888888',
        green:   '#00FF88',
        danger:  '#FF3366',
        wire:    '#2A2A2A',
      },
      fontFamily: {
        sans: ['"Space Grotesk"', 'Inter', 'ui-sans-serif', 'system-ui', 'sans-serif'],
        mono: ['"JetBrains Mono"', 'ui-monospace', 'SFMono-Regular', 'monospace'],
      },
      maxWidth: {
        container: '1280px',
      },
      tracking: {
        widest2: '0.2em',
      },
    },
  },
  plugins: [],
}
