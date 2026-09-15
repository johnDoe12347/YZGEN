@extends('layouts.app')

@section('content')

<div class="container-fluid">
<div class="row justify-content-start">

    {{-- LEFT MENU --}}
    @include('layouts.left-menu')

    {{-- MAIN CONTENT --}}
    <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

        <div class="row pt-3">

            <div class="col-md-12">

                {{-- PAGE TITLE --}}
                <div class="d-flex justify-content-between align-items-center mb-3">

                    <p class="fw-bold mb-0" style="font-size: 20px;">
                        Expense Type
                    </p>

                </div>


                {{-- SUCCESS / ERROR MESSAGE --}}
                @include('session-messages')


                {{-- MAIN CARD --}}
                <div
                    class="card border-0 shadow-sm"
                    style="border-radius: 10px;"
                >

                    {{-- FILTER BODY --}}
                    <div class="card-body p-3">

                        <form
                            action="{{ route('expensetypes.index') }}"
                            method="GET"
                            id="expenseTypeFilter"
                        >

                            <div class="row g-2 align-items-end">

                                {{-- SEARCH --}}
                                <div class="col-12 col-md-5 col-lg-4">


                                    <div class="input-group">

                                        <span class="input-group-text bg-white">

                                            <i class="fa-solid fa-magnifying-glass text-secondary"></i>

                                        </span>

                                        <input
                                            type="text"
                                            name="search"
                                            id="search"
                                            class="form-control"
                                            placeholder="Search expense type name..."
                                            value="{{ request('search') }}"
                                            autocomplete="off"
                                        >

                                    </div>

                                </div>


                                {{-- BUTTONS --}}
                                <div class="col-12 col-md-7 col-lg-8">

                                    <div class="d-flex gap-2">

                                        {{-- RESET --}}
                                        <a
                                            href="{{ route('expensetypes.index') }}"
                                            class="btn btn-outline-secondary"
                                        >

                                            <i class="fa-solid fa-rotate-left me-1"></i>

                                            Reset

                                        </a>


                                        {{-- ADD EXPENSE TYPE --}}
                                        <a
                                            href="{{ route('expensetypes.create') }}"
                                            class="btn btn-outline-primary ms-auto"
                                        >

                                            <i class="fa-solid fa-plus me-1"></i>

                                            Add Expense Type

                                        </a>

                                    </div>

                                </div>

                            </div>

                        </form>

                    </div>


                    {{-- TABLE BODY --}}
                    <div class="card-body pt-0 px-3 pb-3">

                        <div class="table-responsive">

                            <table
                                class="table table-bordered table-hover align-middle mb-0"
                            >

                                <thead class="table-light">

                                    <tr>

                                        <th
                                            class="text-center text-nowrap"
                                            style="width: 70px;"
                                        >
                                            No.
                                        </th>

                                        <th class="text-nowrap">
                                            Expense Type Name
                                        </th>

                                        <th class="text-nowrap">
                                            Description
                                        </th>

                                        <th
                                            class="text-nowrap"
                                            style="width: 180px;"
                                        >
                                            Actions
                                        </th>

                                    </tr>

                                </thead>


                                <tbody>

                                    @forelse($expense_types as $index => $expense_type)

                                        <tr>

                                            {{-- NUMBER --}}
                                            <td class="text-center">

                                                {{ $expense_types->firstItem() + $index }}

                                            </td>


                                            {{-- NAME --}}
                                            <td>

                                                {{ $expense_type->expense_type_name }}

                                            </td>


                                            {{-- DESCRIPTION --}}
                                            <td>

                                                {{ $expense_type->expense_type_description ?? '-' }}

                                            </td>


                                            {{-- ACTIONS --}}
                                            <td class="text-nowrap">

                                                {{-- EDIT --}}
                                                <a
                                                    href="{{ route('expensetypes.edit', $expense_type->id) }}"
                                                    class="btn btn-sm btn-outline-primary"
                                                >

                                                    <i class="fa-solid fa-pen-to-square me-1"></i>

                                                    Edit

                                                </a>


                                                {{-- DELETE --}}
                                                <form
                                                    action="{{ route('expensetypes.destroy', $expense_type->id) }}"
                                                    method="POST"
                                                    style="display:inline-block;"
                                                >

                                                    @csrf
                                                    @method('DELETE')

                                                    <button
                                                        type="submit"
                                                        class="btn btn-sm btn-outline-danger"
                                                        onclick="return confirm('Are you sure you want to delete this expense type?')"
                                                    >

                                                        <i class="fa-solid fa-trash me-1"></i>

                                                        Delete

                                                    </button>

                                                </form>

                                            </td>

                                        </tr>

                                    @empty

                                        <tr>

                                            <td
                                                colspan="4"
                                                class="text-center text-muted py-4"
                                            >

                                                <i class="fa-solid fa-box-open fa-2x mb-2 d-block"></i>

                                                @if(request('search'))

                                                    No expense types found for
                                                    "<strong>{{ request('search') }}</strong>".

                                                @else

                                                    No expense types found.

                                                @endif

                                            </td>

                                        </tr>

                                    @endforelse

                                </tbody>

                            </table>

                        </div>


                        {{-- PAGINATION --}}
                        @if($expense_types->hasPages())

                            <div class="d-flex justify-content-between align-items-center mt-3">
                                {{-- PAGINATION --}}
                                <div>

                                    {{ $expense_types->appends(request()->query())->links() }}

                                </div>

                            </div>

                        @endif

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>

</div>

@endsection
