import api from './api';
import type { Loan, CreateLoanDto } from '../types';

export const loanService = {
  async getAllLoans(): Promise<Loan[]> {
    const response = await api.get<Loan[]>('/loans');
    return response.data;
  },

  async getLoanById(id: number): Promise<Loan> {
    const response = await api.get<Loan>(`/loans/${id}`);
    return response.data;
  },

  async createLoan(loan: CreateLoanDto): Promise<Loan> {
    const response = await api.post<Loan>('/loans', loan);
    return response.data;
  },

  async returnLoan(id: number): Promise<Loan> {
    const response = await api.put<Loan>(`/loans/${id}/return`, {});
    return response.data;
  },

  async deleteLoan(id: number): Promise<void> {
    await api.delete(`/loans/${id}`);
  },
};
