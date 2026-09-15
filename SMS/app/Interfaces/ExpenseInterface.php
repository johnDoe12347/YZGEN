<?php

namespace App\Interfaces;

interface ExpenseInterface
{
    public function getAll(
    $search = null,
    $dateFrom = null,
    $dateTo = null
);

    public function findById($id);

    public function create(array $data);

    public function update($id, array $data);

    public function delete($id);

    public function getExpenseReport(
        $search = null,
        $dateFrom = null,
        $dateTo = null
    );
}