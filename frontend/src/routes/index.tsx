import { createFileRoute } from '@tanstack/react-router'
import { UsersPage } from '../pages/UsersPage/UsersPage'

export const Route = createFileRoute('/')({ 
  component: UsersPage,
})