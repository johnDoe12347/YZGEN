@extends('layouts.app')

@section('content')

<div class="container-fluid">

    ```
    <div class="row justify-content-start">

        {{-- =====================================================
        LEFT MENU
    ====================================================== --}}
        @include('layouts.left-menu')


        {{-- =====================================================
        MAIN CONTENT
    ====================================================== --}}
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row pt-4">

                <div class="col-md-12">

                    {{-- =================================================
                    PAGE TITLE
                ================================================== --}}
                    <p class="fw-bold my-2" style="font-size: 20px;">
                        Expense List
                    </p>


                    {{-- =================================================
                    SUCCESS MESSAGE
                ================================================== --}}
                    @if (session()->has('success'))

                    <div class="alert alert-success alert-dismissible fade show" role="alert">

                        {{ session('success') }}

                        <button type="button" class="btn-close" data-bs-dismiss="alert">
                        </button>

                    </div>

                    @endif


                    {{-- =================================================
                    ERROR MESSAGE
                ================================================== --}}
                    @if (session()->has('error'))

                    <div class="alert alert-danger alert-dismissible fade show" role="alert">

                        {{ session('error') }}

                        <button type="button" class="btn-close" data-bs-dismiss="alert">
                        </button>

                    </div>

                    @endif


                    {{-- =====================================================
                    MAIN CARD
                ====================================================== --}}
                    <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px;">


                        {{-- =================================================
                        SEARCH + DATE FILTER + ADD NEW
                    ================================================== --}}
                        <div class="mb-3">

                            <form action="{{ route('expenses.index') }}" method="GET">

                                <div class="row g-2 align-items-end">


                                    {{-- SEARCH --}}
                                    <div class="col-12 col-md-6 col-lg-4">

                                        <label for="search" class="form-label fw-semibold mb-1">

                                            Search

                                        </label>

                                        <div class="input-group">

                                            <span class="input-group-text bg-white">

                                                <i class="fa-solid fa-magnifying-glass text-secondary"></i>

                                            </span>

                                            <input type="text" name="search" id="search" value="{{ request('search') }}"
                                                class="form-control" placeholder="Expense name, description, type..."
                                                autocomplete="off">

                                        </div>

                                    </div>


                                    {{-- DATE FROM --}}
                                    <div class="col-12 col-md-3 col-lg-2">

                                        <label for="date_from" class="form-label fw-semibold mb-1">

                                            From Date

                                        </label>

                                        <input type="date" name="date_from" id="date_from"
                                            value="{{ request('date_from') }}" class="form-control">

                                    </div>


                                    {{-- DATE TO --}}
                                    <div class="col-12 col-md-3 col-lg-2">

                                        <label for="date_to" class="form-label fw-semibold mb-1">

                                            To Date

                                        </label>

                                        <input type="date" name="date_to" id="date_to" value="{{ request('date_to') }}"
                                            class="form-control">

                                    </div>


                                    {{-- SEARCH BUTTON --}}
                                    <div class="col-12 col-md-6 col-lg-auto">

                                        <button type="submit" class="btn btn-outline-primary">

                                            <i class="fa-solid fa-magnifying-glass me-1"></i>

                                            Search

                                        </button>

                                    </div>


                                    {{-- RESET BUTTON --}}
                                    @if (request('search') || request('date_from') || request('date_to'))

                                    <div class="col-12 col-md-6 col-lg-auto">

                                        <a href="{{ route('expenses.index') }}" class="btn btn-outline-secondary">

                                            <i class="fa-solid fa-rotate-left me-1"></i>

                                            Reset

                                        </a>

                                    </div>

                                    @endif


                                    {{-- ADD NEW --}}
                                    @if (
                                    Auth::check() &&
                                    in_array(Auth::user()->role, ['Admin', 'SysAdmin'])
                                    )

                                    <div class="col-12 col-lg-auto ms-lg-auto">

                                        <a href="{{ route('expenses.create') }}" class="btn btn-outline-primary">

                                            <i class="fa-solid fa-plus me-1"></i>

                                            @lang('localizationkeys.AddNew')

                                        </a>

                                    </div>

                                    @endif

                                </div>

                            </form>

                        </div>


                        {{-- =================================================
                        ACTIVE FILTER INFORMATION
                    ================================================== --}}
                        @if (request('search') || request('date_from') || request('date_to'))

                        <div class="mb-3">

                            <small class="text-muted">

                                Showing results

                                @if (request('search'))

                                for

                                <strong>
                                    "{{ request('search') }}"
                                </strong>

                                @endif

                                @if (request('date_from'))

                                from

                                <strong>
                                    {{ \Carbon\Carbon::parse(request('date_from'))->format('d/m/Y') }}
                                </strong>

                                @endif

                                @if (request('date_to'))

                                to

                                <strong>
                                    {{ \Carbon\Carbon::parse(request('date_to'))->format('d/m/Y') }}
                                </strong>

                                @endif

                            </small>

                        </div>

                        @endif


                        {{-- =================================================
                        EXPENSE TABLE
                    ================================================== --}}
                        <div class="table-responsive" style="
                            max-height: 550px;
                            overflow-y: auto;
                        ">

                            <table class="table table-bordered table-hover align-middle mb-0">

                                {{-- =================================================
                                TABLE HEADER
                            ================================================== --}}
                                <thead class="table-light" style="
                                    position: sticky;
                                    top: 0;
                                    z-index: 2;
                                ">

                                    <tr>

                                        <th class="text-center text-nowrap">
                                            No.
                                        </th>

                                        <th class="text-nowrap">
                                            Expense Name
                                        </th>

                                        <th class="text-nowrap">
                                            Expense Date
                                        </th>

                                        <th class="text-nowrap">
                                            Description
                                        </th>

                                        <th class="text-center text-nowrap">
                                            Items
                                        </th>

                                        <th class="text-end text-nowrap">
                                            Total Cost
                                        </th>

                                        <th class="text-nowrap">
                                            Notes
                                        </th>

                                        <th class="text-center text-nowrap" style="min-width: 220px;">

                                            @lang('localizationkeys.Actions')

                                        </th>

                                    </tr>

                                </thead>


                                {{-- =================================================
                                TABLE BODY
                            ================================================== --}}
                                <tbody>

                                    @forelse ($expenses as $index => $expense)

                                    @php

                                    /*
                                    * Make sure expenseItems
                                    * is always treated as a collection.
                                    */
                                    $items = $expense->expenseItems ?? collect();


                                    /*
                                    * Calculate total cost.
                                    *
                                    * cost × count
                                    */
                                    $totalCost = $items->sum(function ($item) {

                                    $cost = (float) ($item->expense_cost_amount ?? 0);

                                    $count = (int) ($item->count ?? 1);

                                    return $cost * $count;

                                    });

                                    @endphp


                                    <tr>


                                        {{-- =================================================
                                            NUMBER
                                        ================================================== --}}
                                        <td class="text-center">

                                            {{ $index + 1 }}

                                        </td>


                                        {{-- =================================================
                                            EXPENSE NAME
                                        ================================================== --}}
                                        <td>

                                            <strong>
                                                {{ $expense->expense_header_name ?? '-' }}
                                            </strong>

                                        </td>


                                        {{-- =================================================
                                            EXPENSE DATE
                                        ================================================== --}}
                                        <td class="text-nowrap">

                                            @if ($expense->expensed_at)

                                            {{ \Carbon\Carbon::parse(
                                                    $expense->expensed_at
                                                )->format('d/m/Y') }}

                                            @else

                                            -

                                            @endif

                                        </td>


                                        {{-- =================================================
                                            DESCRIPTION
                                        ================================================== --}}
                                        <td>

                                            {{ $expense->expense_header_description ?? '-' }}

                                        </td>


                                        {{-- =================================================
                                            ITEM COUNT
                                        ================================================== --}}
                                        <td class="text-center">

                                            {{ $items->count() }}

                                        </td>


                                        {{-- =================================================
                                            TOTAL COST
                                        ================================================== --}}
                                        <td class="text-end text-nowrap">

                                            <strong>

                                                {{ number_format(
                                                    $totalCost,
                                                    2
                                                ) }}

                                            </strong>

                                        </td>


                                        {{-- =================================================
                                            NOTES
                                        ================================================== --}}
                                        <td>

                                            {{ $expense->notes ?? '-' }}

                                        </td>


                                        {{-- =================================================
                                            ACTIONS
                                        ================================================== --}}
                                        <td class="text-center" style="white-space: nowrap;">


                                            {{-- VIEW --}}
                                            <a href="{{ route(
                                                'expenses.show',
                                                $expense->id
                                            ) }}" class="btn btn-outline-primary btn-sm">

                                                <i class="fa-solid fa-eye me-1"></i>

                                                @lang('localizationkeys.ViewItem')

                                            </a>


                                            {{-- ADMIN / SYSADMIN --}}
                                            @if (
                                            Auth::check() &&
                                            in_array(
                                            Auth::user()->role,
                                            ['Admin', 'SysAdmin']
                                            )
                                            )


                                            {{-- EDIT --}}
                                            <a href="{{ route(
                                                    'expenses.edit',
                                                    $expense->id
                                                ) }}" class="btn btn-outline-primary btn-sm">

                                                <i class="fa-solid fa-pen-to-square me-1"></i>

                                                @lang('localizationkeys.Edit')

                                            </a>


                                            {{-- DELETE --}}
                                            <form action="{{ route(
                                                        'expenses.destroy',
                                                        $expense->id
                                                    ) }}" method="POST" style="display:inline-block;"
                                                onsubmit="return confirm('Are you sure to delete this expense?');">

                                                @csrf

                                                @method('DELETE')

                                                <button type="submit" class="btn btn-outline-danger btn-sm">

                                                    <i class="fa-solid fa-trash me-1"></i>

                                                    @lang('localizationkeys.Delete')

                                                </button>

                                            </form>

                                            @endif

                                        </td>

                                    </tr>


                                    @empty

                                    {{-- =================================================
                                        NO DATA
                                    ================================================== --}}
                                    <tr>

                                        <td colspan="8" class="text-center text-muted py-5">

                                            <i class="fa-solid fa-receipt fa-2x mb-2 d-block"></i>


                                            @if (
                                            request('search') ||
                                            request('date_from') ||
                                            request('date_to')
                                            )

                                            No expenses found for the selected filters.

                                            @else

                                            @lang('localizationkeys.NoDataFound')

                                            @endif

                                        </td>

                                    </tr>

                                    @endforelse

                                </tbody>

                            </table>

                        </div>


                        {{-- =====================================================
                        BOTTOM SECTION
                    ====================================================== --}}
                        @if ($expenses->count() > 0)

                        @php

                        /*
                        * Calculate all expenses total.
                        */
                        $grandTotal = $expenses->sum(function ($expense) {

                        $items = $expense->expenseItems ?? collect();

                        return $items->sum(function ($item) {

                        $cost = (float) ($item->expense_cost_amount ?? 0);

                        $count = (int) ($item->count ?? 1);

                        return $cost * $count;

                        });

                        });

                        @endphp


                        <div class="d-flex justify-content-end align-items-center mt-3">

                            <h6 class="fw-bold mb-0">

                                Total Cost:

                                <span class="text-danger ms-2">

                                    {{ number_format(
                                        $grandTotal,
                                        2
                                    ) }}

                                </span>

                            </h6>

                        </div>

                        @endif


                    </div>

                </div>

            </div>

        </div>

    </div>
    ```

</div>

</div>

@endsection