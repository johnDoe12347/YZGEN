<?php

namespace App\Exports;

use App\Models\ExpenseHeader;
use Maatwebsite\Excel\Concerns\FromCollection;
use Maatwebsite\Excel\Concerns\WithHeadings;
use Maatwebsite\Excel\Concerns\WithMapping;
use Maatwebsite\Excel\Concerns\ShouldAutoSize;

class ExpenseReportExport implements
    FromCollection,
    WithHeadings,
    WithMapping,
    ShouldAutoSize
{
    protected $search;
    protected $dateFrom;
    protected $dateTo;

    public function __construct(
        $search = null,
        $dateFrom = null,
        $dateTo = null
    ) {
        $this->search = $search;
        $this->dateFrom = $dateFrom;
        $this->dateTo = $dateTo;
    }

    /**
     * Get expense report data.
     */
    public function collection()
    {
        $query = ExpenseHeader::with([
            'expenseItems.expenseType',
            'createdBy',
            'updatedBy',
        ]);

        /*
         * Search
         */
        if (!empty($this->search)) {

            $search = $this->search;

            $query->where(function ($q) use ($search) {

                $q->where(
                    'expense_header_name',
                    'like',
                    '%' . $search . '%'
                )

                ->orWhere(
                    'expense_header_description',
                    'like',
                    '%' . $search . '%'
                )

                ->orWhere(
                    'notes',
                    'like',
                    '%' . $search . '%'
                )

                ->orWhereHas(
                    'expenseItems.expenseType',
                    function ($typeQuery) use ($search) {

                        $typeQuery->where(
                            'expense_type_name',
                            'like',
                            '%' . $search . '%'
                        );
                    }
                );
            });
        }

        /*
         * Date From
         */
        if (!empty($this->dateFrom)) {

            $query->whereDate(
                'expensed_at',
                '>=',
                $this->dateFrom
            );
        }

        /*
         * Date To
         */
        if (!empty($this->dateTo)) {

            $query->whereDate(
                'expensed_at',
                '<=',
                $this->dateTo
            );
        }

        return $query
            ->orderByDesc('id')
            ->get()
            ->flatMap(function ($expense) {

                /*
                 * Create one Excel row
                 * for each expense item.
                 */
                return $expense->expenseItems->map(
                    function ($item) use ($expense) {

                        return (object) [
                            'expense' => $expense,
                            'item' => $item,
                        ];
                    }
                );
            });
    }

    /**
     * Excel headings.
     */
    public function headings(): array
    {
        return [
            '#',
            'Expense Header Name',
            'Expense Description',
            'Expense Date',
            'Expense Type',
            'Count',
            'Cost',
            'Total Cost',
            'Notes',
            'Created By',
            'Updated By',
        ];
    }

    /**
     * Map each row.
     */
    public function map($row): array
    {
        static $index = 0;

        $index++;

        $expense = $row->expense;
        $item = $row->item;

        $count = $item->count ?? 1;

        $cost = $item->expense_cost_amount ?? 0;

        $totalCost = $count * $cost;

        return [
            $index,

            $expense->expense_header_name ?? '-',

            $expense->expense_header_description ?? '-',

            $expense->expensed_at
                ? \Carbon\Carbon::parse(
                    $expense->expensed_at
                )->format('d/m/Y')
                : '-',

            $item->expenseType->expense_type_name ?? '-',

            $count,

            $cost,

            $totalCost,

            $item->notes
                ?? $expense->notes
                ?? '-',

            $expense->createdBy->name
                ?? $expense->createdBy->username
                ?? '-',

            $expense->updatedBy->name
                ?? $expense->updatedBy->username
                ?? '-',
        ];
    }
}

