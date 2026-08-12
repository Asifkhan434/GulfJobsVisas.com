module.exports = {
  content: [
    './*.aspx',
    './*.ascx',
    './*.master',
    './*.cs',
    './Controls/**/*.ascx',
    './Controls/**/*.cs',
    './Handlers/**/*.ashx',
    './assets/**/*.js'
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eff6ff',
          100: '#dbeafe',
          500: '#0B5ED7',
          600: '#0954c7',
          700: '#084DB2'
        },
        navy: {
          700: '#17375e',
          800: '#0F2747',
          900: '#091a31'
        },
        surface: '#FFFFFF',
        canvas: '#F5F8FC',
        border: '#E4EAF2',
        text: {
          primary: '#172033',
          muted: '#667085'
        },
        success: '#25D366'
      },
      maxWidth: {
        site: '1280px'
      },
      borderRadius: {
        card: '8px'
      },
      boxShadow: {
        soft: '0 8px 24px rgba(15, 39, 71, 0.06)'
      }
    }
  }
};
