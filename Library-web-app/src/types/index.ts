export interface Book {
  id: number;
  title: string;
  author: string;
  isbn: string;
  publishedDate: string;
  totalCopies: number;
  availableCopies: number;
  description: string;
  publisher: string;
  isActive: boolean;
}

export interface CreateBookDto {
  title: string;
  author: string;
  isbn: string;
  publishedDate: string;
  totalCopies: number;
  description: string;
  publisher: string;
}

export const LoanStatus = {
  Active: 0,
  Returned: 1,
  Overdue: 2
} as const;

export type LoanStatus = typeof LoanStatus[keyof typeof LoanStatus];

export interface Loan {
  id: number;
  bookId: number;
  bookTitle: string;
  borrowerName: string;
  borrowerEmail: string;
  borrowerPhone: string;
  loanDate: string;
  dueDate: string;
  returnDate: string | null;
  status: LoanStatus;
}

export interface CreateLoanDto {
  bookId: number;
  borrowerName: string;
  borrowerEmail: string;
  borrowerPhone: string;
  loanDate: string;
  loanDurationDays: number;
}

export interface DeactivateBookDto {
  bookId: number;
  reason: string;
  deactivatedBy: string;
  originalPrice?: number;
  discountPercentage?: number;
}

export interface BookLiquidationDto {
  id: number;
  bookDeactivationId: number;
  remainingStock: number;
  originalPrice: number;
  discountPercentage: number;
  liquidationPrice: number;
  liquidationDate: string;
  notes: string;
}

export interface BookDeactivationDto {
  id: number;
  bookId: number;
  bookTitle: string;
  bookISBN: string;
  deactivationDate: string;
  reason: string;
  deactivatedBy: string;
  stockAtDeactivation: number;
  liquidation?: BookLiquidationDto;
}
