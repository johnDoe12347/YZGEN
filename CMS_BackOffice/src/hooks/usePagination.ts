import { useMemo } from "react";

export interface UsePaginationOptions {
  pageSize?: number;
  onPageChange?: (page: number) => void;
  serverPagination?: {
    from?: number;
    last_page?: number;
  };
}

export const usePagination = <T>(
  items: T[],
  currentPage: number,
  options: UsePaginationOptions = {}
) => {
  const pageSize = options.pageSize ?? 10;
  const totalItems = items.length;
  const computedTotalPages = Math.max(1, Math.ceil(totalItems / pageSize));
  const totalPages = options.serverPagination?.last_page ?? computedTotalPages;
  const safeCurrentPage = Math.min(Math.max(1, currentPage), totalPages);

  return useMemo(() => {
    const paginatedItems = options.serverPagination
      ? items
      : items.slice((safeCurrentPage - 1) * pageSize, (safeCurrentPage - 1) * pageSize + pageSize);

    const from = options.serverPagination?.from ?? (
      totalItems === 0 ? 0 : (safeCurrentPage - 1) * pageSize + 1
    );

    const to = paginatedItems.length === 0 ? 0 : from + paginatedItems.length - 1;

    return {
      paginatedItems,
      totalPages,
      from,
      to,
    };
  }, [items, options.serverPagination, pageSize, safeCurrentPage, totalItems, totalPages]);
};