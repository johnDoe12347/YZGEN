<?php

namespace App\Http\Controllers;

use App\Http\Requests\ExpenseTypeStoreRequest;
use App\Interfaces\ExpenseTypeInterface;
use Illuminate\Http\RedirectResponse;
use Illuminate\Support\Facades\Auth;
use Illuminate\View\View;
use Illuminate\Http\Request;

class ExpenseTypeController extends Controller
{
    protected ExpenseTypeInterface $expenseTypeRepository;
    public function __construct(ExpenseTypeInterface $expenseTypeRepository) {
        $this->expenseTypeRepository = $expenseTypeRepository;
    }

    public function index(Request $request): View
    {
        $search = $request->input('search');
        $expense_types = $this->expenseTypeRepository->paginate(10,$search);

        return view(
            'expensetypes.list',
            compact('expense_types')
        );
    }

    public function create(): View
    {
        return view('expensetypes.create');
    }

    public function store(ExpenseTypeStoreRequest $request): RedirectResponse {
        try {
            $userId = Auth::user()->id;

            $this->expenseTypeRepository->create([
                'expense_type_name' => $request->expense_type_name,
                'expense_type_description' => $request->expense_type_description,
                'created_by' => $userId,
            ]);

            return redirect()
                ->route('expensetypes.index')
                ->with('success','Expense type created successfully.');
        } catch (\Throwable $e) {
            return back()
                ->withInput()
                ->with('error','Failed to create expense type: ' . $e->getMessage());
        }
    }

    public function edit(int $id): View
    {
        $expense_type = $this->expenseTypeRepository->find($id);

        return view(
            'expensetypes.edit',
            compact('expense_type')
        );
    }

    public function update(ExpenseTypeStoreRequest $request,int $id): RedirectResponse {
        try {
            $userId = Auth::user()->id;

            $this->expenseTypeRepository->update(
                $id,
                [
                    'expense_type_name' => $request->expense_type_name,
                    'expense_type_description' => $request->expense_type_description,
                    'updated_by' => $userId,
                ]
            );

            return redirect()
                ->route('expensetypes.index')
                ->with(
                    'success',
                    'Expense type updated successfully.'
                );
        } catch (\Throwable $e) {
            return back()
                ->withInput()
                ->with(
                    'error',
                    'Failed to update expense type: ' . $e->getMessage()
                );
        }
    }

    public function destroy(int $id): RedirectResponse
    {
        try {
            $this->expenseTypeRepository->delete($id);

            return redirect()
                ->route('expensetypes.index')
                ->with(
                    'success',
                    'Expense type deleted successfully.'
                );
        } catch (\Throwable $e) {
            return back()
                ->with(
                    'error',
                    'Failed to delete expense type: ' . $e->getMessage()
                );
        }
    }
}