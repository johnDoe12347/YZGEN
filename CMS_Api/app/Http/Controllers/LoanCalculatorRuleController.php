<?php

namespace App\Http\Controllers;

use App\Http\Requests\LoanCalculatorRuleCreateRequest;
use App\Http\Requests\LoanCalculatorRuleUpdateRequest;
use App\Http\Resources\LoanCalculatorRuleResource;
use App\Interfaces\ILoanCalculatorRuleRepository;
use App\Responses\ApiResponse;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Log;

class LoanCalculatorRuleController extends RBACController
{
    protected ILoanCalculatorRuleRepository $repo;

    public function __construct(ILoanCalculatorRuleRepository $repo)
    {
        $this->repo = $repo;
    }

    //frontend integration : apiUrl - https://tst-cms-api.samuraigiant.com/api/v1/loan-calculator-rule?lng=en 
    public function getLoanCalculatorRuleByLng()
    {
        try {
            $lng = request()->query('lng');
            $loansByLng = $this->repo->getByLng($lng);
            return ApiResponse::sendResponse(LoanCalculatorRuleResource::collection($loansByLng), 'Loan Calculate Rules (public view support) retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Loan Calculate Rules');
        }
    }

    public function index()
    {
        try {
            $LoanCalculateRules = $this->repo->getAll();
            return ApiResponse::sendResponse( LoanCalculatorRuleResource::collection($LoanCalculateRules), 'Loan Calculate Rules retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Loan Calculate Rules');
        }
    }

    public function store(LoanCalculatorRuleCreateRequest $request)
    {
        $this->authorizeAccess('enable_create');
        try {
             Cache::flush();
            $data = $request->validated();

            $LoanCalculateRule = $this->repo->create($data);

            return ApiResponse::sendResponse(new LoanCalculatorRuleResource($LoanCalculateRule), 'Loan Calculate Rule created successfully', 201);
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to create Loan Calculate Rule');
        }
    }

    public function show($id)
    {
        try {
            $LoanCalculateRule = $this->repo->getById($id);

            if (!$LoanCalculateRule) {
                return ApiResponse::sendResponseFailed([], 'LoanCalculateRule not found', 404);
            }

            return ApiResponse::sendResponse(new LoanCalculatorRuleResource($LoanCalculateRule), 'Loan Calculate Rule retrieved successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to retrieve Loan Calculate Rule');
        }
    }

    public function update(LoanCalculatorRuleUpdateRequest $request, $id)
    {
        $this->authorizeAccess('enable_update');
        try {
            cache::flush();
            $LoanCalculateRule = $this->repo->getById($id);
            if (!$LoanCalculateRule) {
                return ApiResponse::sendResponseFailed([], 'LoanCalculateRule not found', 404);
            }
            $data = $request->validated();
            $updatedLoanCalculateRule = $this->repo->update($id, $data);

            return ApiResponse::sendResponse(new LoanCalculatorRuleResource($updatedLoanCalculateRule), 'Loan Calculate Rule updated successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to update Loan Calculate Rule');
        }
    }

    public function destroy($id)
    {
        $this->authorizeAccess('enable_delete');
        try {
            cache::flush();
            $LoanCalculateRule = $this->repo->getById($id);

            if (!$LoanCalculateRule) {
                return ApiResponse::sendResponseFailed([], 'Loan Calculate Rule not found', 404);
            }
            $this->repo->delete($id);
            return ApiResponse::sendResponse([], 'Loan Calculate Rule deleted successfully');
        } catch (\Exception $e) {
            return ApiResponse::sendResponseFailed([], 'Failed to delete Loan Calculate Rule');
        }
    }
}