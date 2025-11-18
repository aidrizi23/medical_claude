# Clinic Frontend

Next.js 15 frontend for the Clinic Booking System.

## Features

- Multi-language support (Albanian, English, Italian)
- Responsive design with Tailwind CSS
- shadcn/ui components
- JWT authentication
- Real-time appointment booking
- Mobile-optimized

## Quick Start

1. Install Node.js 18+
2. Run `npm install`
3. Create `.env.local` with `NEXT_PUBLIC_API_URL`
4. Run `npm run dev`
5. Navigate to `http://localhost:3000`

## Project Structure

- **app/[locale]/** - Internationalized pages
- **components/** - Reusable components
  - **ui/** - shadcn/ui components
  - **layout/** - Layout components
- **contexts/** - React contexts (Auth)
- **lib/** - Utilities and API client
- **messages/** - i18n translations
- **types/** - TypeScript interfaces

## Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm start` - Start production server
- `npm run lint` - Run ESLint

## Internationalization

The app supports multiple languages. To add a new language:

1. Add locale to `i18n/routing.ts`
2. Create `messages/{locale}.json`
3. Update middleware matcher

## Deployment

### Vercel (Recommended)

1. Push to GitHub
2. Import on Vercel
3. Set `NEXT_PUBLIC_API_URL` environment variable
4. Deploy

### Docker

```bash
docker build -t clinic-frontend .
docker run -p 3000:3000 clinic-frontend
```

## Environment Variables

- `NEXT_PUBLIC_API_URL` - Backend API URL
