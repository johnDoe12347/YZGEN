<?php

namespace App\Responses;
use Illuminate\Support\Facades\DB;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Support\Facades\Log;

class ApiResponse
{
    public static function rollback($e, $message ="Something went wrong! Process not completed"){
        DB::rollBack();
        self::throw($e, $message);
    }

    public static function throw($e, $message ="Something went wrong! Process not completed"){
        Log::info($e);
        throw new HttpResponseException(response()->json(["message"=> $message], 500));
    }

    public static function sendResponse($result , $message ,$code=200){
        $response=[
            'success' => true,
            'data'    => $result
        ];
        if(!empty($message)){
            $response['message'] =$message;
        }
        return response()->json($response, $code);
    }

    public static function sendResponseWithPagination($paginator, $data, $message = '', $code = 200)
    {
        $response = [
            'success'      => true,
            'current_page' => $paginator->currentPage(),
            'data'         => $data,
            'from'         => $paginator->firstItem(),
            'last_page'    => $paginator->lastPage(),
            'per_page'     => $paginator->perPage(),
            'to'           => $paginator->lastItem(),
            'total'        => $paginator->total(),
        ];

        if (!empty($message)) {
            $response['message'] = $message;
        }

        return response()->json($response, $code);
    }

    public static function sendResponseFailed($result , $message ,$code=500){
        $response=[
            'success' => false,
            'data'    => $result
        ];
        if(!empty($message)){
            $response['message'] =$message;
        }
        return response()->json($response, $code);
    }

}