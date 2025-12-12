import api from './api';
import type { BookDeactivationDto, DeactivateBookDto, BookLiquidationDto } from '../types';

export const bookDeactivationService = {
  async deactivateBook(deactivateDto: DeactivateBookDto): Promise<BookDeactivationDto> {
    const response = await api.post<BookDeactivationDto>('/bookdeactivation', deactivateDto);
    return response.data;
  },

  async getAllDeactivations(): Promise<BookDeactivationDto[]> {
    const response = await api.get<BookDeactivationDto[]>('/bookdeactivation');
    return response.data;
  },

  async getDeactivationByBookId(bookId: number): Promise<BookDeactivationDto> {
    const response = await api.get<BookDeactivationDto>(`/bookdeactivation/book/${bookId}`);
    return response.data;
  },

  async getActiveLiquidations(): Promise<BookLiquidationDto[]> {
    const response = await api.get<BookLiquidationDto[]>('/bookdeactivation/liquidations');
    return response.data;
  },
};
