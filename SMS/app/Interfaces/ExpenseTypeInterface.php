<?php

namespace App\Interfaces;

use App\Models\ExpenseType;
use Illuminate\Database\Eloquent\Collection;

interface ExpenseTypeInterface
{
    public function all(): Collection;
    public function find(int $id): ExpenseType;
    public function create(array $data): ExpenseType;
    public function update(int $id, array $data): ExpenseType;
    public function delete(int $id): bool;
    public function paginate(int $perPage = 10, ?string $search = null);
}