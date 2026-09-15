<?php

namespace App\Repositories;

use App\Interfaces\ExpenseInterface;
use App\Models\ExpenseHeader;
use App\Models\ExpenseItem;
use Carbon\Carbon;
use Illuminate\Support\Facades\DB;

class ExpenseRepository implements ExpenseInterface
{
public function getAll($search = null,$dateFrom = null,$dateTo = null
) {
    $query = ExpenseHeader::with(['expenseItems.expenseType','createdBy','updatedBy',]);

    if (!empty($search)) {

        $query->where(function ($q) use ($search) {
            $q->where('expense_header_name','like','%' . $search . '%')
            ->orWhere('expense_header_description','like','%' . $search . '%')
            ->orWhere('notes','like','%' . $search . '%')
            ->orWhereHas('expenseItems.expenseType',
                function ($typeQuery) use ($search) {
                    $typeQuery->where('expense_type_name','like','%' . $search . '%');
                }
            )

            ->orWhereHas('expenseItems',
                function ($itemQuery) use ($search) {
                    $itemQuery->where('notes','like','%' . $search . '%');
                }
            );
        });
    }

    if (!empty($dateFrom)) {

        $query->whereDate('expensed_at','>=',$dateFrom);
    }

    if (!empty($dateTo)) {

        $query->whereDate('expensed_at','<=',$dateTo);
    }

    return $query
        ->orderByDesc('id')
        ->paginate(10)
        ->withQueryString();
}

    public function findById($id)
    {
        return ExpenseHeader::with(['expenseItems.expenseType','createdBy','updatedBy',])->findOrFail($id);
    }

    public function create(array $data)
    {
        return DB::transaction(function () use ($data) {

            $expensedAt = null;

            if (!empty($data['expensed_at'])) {

                $expensedAt = Carbon::createFromFormat('d/m/Y',$data['expensed_at'])->format('Y-m-d');
            }

            $userId = isset($data['created_by'])? (int) $data['created_by']: null;
            $expenseHeader = ExpenseHeader::create([
                'expense_header_name' => $data['expense_header_name'],
                'expense_header_description' => $data['expense_header_description'] ?? null,
                'expensed_at' => $expensedAt,
                'notes' => $data['notes'] ?? null,
                'created_by' => $userId,
                'updated_by' => $userId,
            ]);

            if (!empty($data['items'])) {

                foreach ($data['items'] as $item) {

                    ExpenseItem::create([

                        'expense_header_id' => $expenseHeader->id,
                        'expense_type_id' => $item['expense_type_id'],
                        'expense_cost_amount' => $item['expense_cost_amount'],
                        'count' => $item['count'] ?? 1,
                        'attached_file_url' => $item['attached_file_url'] ?? null,
                        'notes' => $item['notes'] ?? null,
                        'created_by' => $userId,
                        'updated_by' => $userId,
                    ]);
                }
            }

            return $expenseHeader->load(['expenseItems.expenseType','createdBy','updatedBy',]);
        });
    }

    public function update($id, array $data)
    {
        return DB::transaction(function () use ($id, $data) {

            $expenseHeader = ExpenseHeader::findOrFail($id);
            $userId = isset($data['updated_by'])? (int) $data['updated_by']: null;
            $expensedAt = null;

            if (!empty($data['expensed_at'])) {

                $expensedAt =
                    Carbon::createFromFormat('d/m/Y',$data['expensed_at'])->format('Y-m-d');
            }

            $expenseHeader->update([

                'expense_header_name' => $data['expense_header_name'],
                'expense_header_description' => $data['expense_header_description'] ?? null,
                'expensed_at' => $expensedAt,
                'notes' => $data['notes'] ?? null,
                'updated_by' => $userId,
            ]);


            $existingItems = ExpenseItem::where('expense_header_id',$expenseHeader->id)
            ->get()
            ->keyBy('id');

            ExpenseItem::where('expense_header_id',$expenseHeader->id)->delete();

            if (!empty($data['items'])) {

                foreach ($data['items'] as $item) {

                    $itemId = $item['id'] ?? null;
                    $attachedFile = null;

                    if (
                        $itemId && isset($existingItems[$itemId])
                    ) {

                        $attachedFile = $existingItems[$itemId] ->attached_file_url;
                    }

                    if (
                        !empty($item['attached_file_url']) &&
                        is_string($item['attached_file_url'])
                    ) {

                        $attachedFile = $item['attached_file_url'];
                    }

                    ExpenseItem::create([

                        'expense_header_id' => $expenseHeader->id,
                        'expense_type_id' => $item['expense_type_id'],
                        'expense_cost_amount' => $item['expense_cost_amount'],
                        'count' => $item['count'] ?? 1,
                        'attached_file_url' => $attachedFile,
                        'notes' => $item['notes'] ?? null,
                        'created_by' => $userId,
                        'updated_by' => $userId,
                    ]);
                }
            }

            return $expenseHeader->load([ 'expenseItems.expenseType','createdBy','updatedBy',]);
        });
    }

    public function delete($id)
    {
        return DB::transaction(function () use ($id) {

            $expenseHeader = ExpenseHeader::findOrFail($id);
            ExpenseItem::where( 'expense_header_id',$expenseHeader->id)->delete();

            return $expenseHeader->delete();
        });
    }

    public function getExpenseReport(
        $search = null,
        $dateFrom = null,
        $dateTo = null
    ) {
        $query = ExpenseItem::with(['expenseHeader','expenseType',]);

        if (!empty($search)) {

            $query->where(function ($q) use ($search) {

                $q->whereHas('expenseHeader',
                    function ($headerQuery) use ($search) {

                        $headerQuery
                            ->where('expense_header_name','like','%' . $search . '%')
                            ->orWhere('expense_header_description','like','%' . $search . '%')
                            ->orWhere('notes','like','%' . $search . '%');
                    }
                )
                ->orWhereHas('expenseType',
                    function ($typeQuery) use ($search) {

                        $typeQuery->where('expense_type_name','like','%' . $search . '%');
                    }
                )

                ->orWhere('notes','like','%' . $search . '%');
            });
        }

        if (!empty($dateFrom)) {

            $query->whereHas('expenseHeader',
                function ($q) use ($dateFrom) {
                    $q->whereDate('expensed_at','>=',$dateFrom);
                }
            );
        }


        if (!empty($dateTo)) {

            $query->whereHas('expenseHeader',
                function ($q) use ($dateTo) {

                    $q->whereDate('expensed_at','<=',$dateTo);
                }
            );
        }

        return $query
            ->orderByDesc('id')
            ->get();
    }
}