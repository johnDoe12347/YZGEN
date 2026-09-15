<?php

namespace App\Http\Controllers;

use App\Http\Requests\ExpenseStoreRequest;
use App\Interfaces\ExpenseInterface;
use App\Interfaces\ExpenseTypeInterface;
use App\Exports\ExpenseReportExport;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Log;
use Illuminate\View\View;
use Maatwebsite\Excel\Facades\Excel;

class ExpenseController extends Controller
{
    protected ExpenseInterface $expenseRepository;

    protected ExpenseTypeInterface $expenseTypeRepository;

    public function __construct(ExpenseInterface $expenseRepository,ExpenseTypeInterface $expenseTypeRepository) {
        $this->expenseRepository = $expenseRepository;
        $this->expenseTypeRepository = $expenseTypeRepository;
    }

   public function index(Request $request): View
{
    $search = $request->input('search');

    $dateFrom = $request->input('date_from');

    $dateTo = $request->input('date_to');

    $expenses = $this->expenseRepository->getAll(
        $search,
        $dateFrom,
        $dateTo
    );

    return view(
        'expenses.list',
        compact(
            'expenses',
            'search',
            'dateFrom',
            'dateTo'
        )
    );
}

    public function create(): View
    {
        $expense_types = $this->expenseTypeRepository->all();
        return view('expenses.create',compact('expense_types'));
    }

    public function store(ExpenseStoreRequest $request): RedirectResponse {

        try {

            $user = Auth::user();

            if (!$user) {

                throw new \Exception(
                    'User is not authenticated.'
                );
            }
            $userId = (int) $user->id;
            $data = $request->validated();
            $data['created_by'] = $userId;
            $data['updated_by'] = $userId;

            if (!empty($data['items'])) {

                foreach (
                    $data['items']
                    as $index => &$item
                ) {

                    if (
                        isset($item['attached_file_url']) &&
                        $item['attached_file_url']
                            instanceof UploadedFile
                    ) {

                        $file = $item['attached_file_url'];
                        $ext = $file->getClientOriginalExtension();
                        $filename = uniqid() . '.' . $ext;
                        $uploadPath = public_path('upload/expense');


                        if (
                            !file_exists($uploadPath)
                        ) {

                            mkdir($uploadPath,0777,
                                true
                            );
                        }

                        $file->move($uploadPath,$filename);

                        if (env('IS_ENABLE_SERVER')) {
                            $item['attached_file_url'] ='/public/upload/expense/' .$filename;

                        } else {
                            $item['attached_file_url'] ='upload/expense/' .$filename;
                        }
                    }
                }

                unset($item);
            }

            $this->expenseRepository->create($data);
            return redirect()
                ->route('expenses.index')
                ->with('success','Expense created successfully.');

        } catch (\Throwable $e) {

            Log::error(
                'Expense create error',
                [
                    'message' =>
                        $e->getMessage(),

                    'trace' =>
                        $e->getTraceAsString(),
                ]
            );


            return back()
                ->withInput()
                ->with(
                    'error',
                    'Unable to create expense: ' .
                    $e->getMessage()
                );
        }
    }

    public function show($id): View
    {
        $expense =$this->expenseRepository->findById($id);

        return view(
            'expenses.show',
            compact('expense')
        );
    }

    public function edit($id): View
    {
        $expense = $this->expenseRepository->findById($id);
        $expense_types =$this->expenseTypeRepository->all();

        return view(
            'expenses.edit',
            compact(
                'expense',
                'expense_types'
            )
        );
    }

    public function update(ExpenseStoreRequest $request,$id): RedirectResponse {

        try {

            $user = Auth::user();

            if (!$user) {

                throw new \Exception(
                    'User is not authenticated.'
                );
            }

            $userId = (int) $user->id;
            $data = $request->validated();
            $data['updated_by'] = $userId;

            if (!empty($data['items'])) {

                foreach (
                    $data['items']
                    as $index => &$item
                ) {
                    if (
                        isset($item['attached_file_url']) &&
                        $item['attached_file_url']
                            instanceof UploadedFile
                    ) {

                        $file = $item['attached_file_url'];
                        $ext = $file->getClientOriginalExtension();
                        $filename = uniqid() . '.' . $ext;
                        $uploadPath = public_path('upload/expense');

                        if (
                            !file_exists($uploadPath)
                        ) {

                            mkdir($uploadPath,0777,
                            true
                            );
                        }

                        $file->move($uploadPath,$filename);

                        if (env('IS_ENABLE_SERVER')) {
                            $item['attached_file_url'] = '/public/upload/expense/' .$filename;
                        } else {
                            $item['attached_file_url'] = 'upload/expense/' .$filename;
                        }
                    }

                    elseif (
                        !empty(
                            $item['existing_attached_file_url']
                        )
                    ) {

                        $item['attached_file_url'] = $item['existing_attached_file_url'];
                    }


                    unset(
                        $item['existing_attached_file_url']
                    );
                }

                unset($item);
            }

            $this->expenseRepository
                ->update(
                    $id,
                    $data
                );


            return redirect()
                ->route('expenses.index')
                ->with('success','Expense updated successfully.');

        } catch (\Throwable $e) {

            Log::error(
                'Expense update error',
                [
                    'expense_id' => $id,
                    'message' => $e->getMessage(),
                ]
            );

            return back()
                ->withInput()
                ->with('error','Unable to update expense: ' .$e->getMessage());
        }
    }

    public function destroy($id): RedirectResponse {
        try {

            $this->expenseRepository ->delete($id);
            return redirect()
                ->route('expenses.index')
                ->with('success','Expense deleted successfully.');

        } catch (\Throwable $e) {

            return back()
                ->with(
                    'error',
                    'Unable to delete expense: ' .
                    $e->getMessage()
                );
        }
    }

    public function expenseReport(Request $request): View {

        $search = $request->input('search');
        $dateFrom =$request->input('date_from');
        $dateTo =$request->input('date_to');
        $items =$this->expenseRepository ->getExpenseReport($search,$dateFrom,$dateTo);

        return view('expenses.expensereport',
            compact('items','search','dateFrom','dateTo')
        );
    }

    public function exportExpenseReport(Request $request) {

        $search =$request->input('search');
        $dateFrom =$request->input('date_from');
        $dateTo =$request->input('date_to');
        
        return Excel::download(

            new ExpenseReportExport($search,$dateFrom,$dateTo
            ),

            'expense-report.xlsx'
        );
    }
}