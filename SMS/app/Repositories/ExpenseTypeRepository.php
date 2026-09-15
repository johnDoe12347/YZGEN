<?php

namespace App\Repositories;

use App\Models\ExpenseType;
use App\Interfaces\ExpenseTypeInterface;
use Illuminate\Database\Eloquent\Collection;

class ExpenseTypeRepository implements ExpenseTypeInterface
{
    public function all(): Collection
    {
        return ExpenseType::orderBy('expense_type_name', 'asc')->get();
    }

    public function find(int $id): ExpenseType
    {
        return ExpenseType::findOrFail($id);
    }

    public function create(array $data): ExpenseType
    {
        return ExpenseType::create($data);
    }

    public function update(int $id, array $data): ExpenseType
    {
        $expenseType = ExpenseType::findOrFail($id);

        $expenseType->update($data);

        return $expenseType->fresh();
    }

    public function delete(int $id): bool
    {
        $expenseType = ExpenseType::findOrFail($id);

        return $expenseType->delete();
    }

   public function paginate(
    int $perPage = 10,
    ?string $search = null
    ) {
        return ExpenseType::query()
        
            ->when($search, function ($query) use ($search) {
                $query->where(
                    'expense_type_name',
                    'like',
                    '%' . $search . '%'
                );
            })
            ->orderBy('id', 'desc')
            ->paginate($perPage);
    }
}