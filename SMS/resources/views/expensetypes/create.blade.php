@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">

            <div class="row pt-4">

                <div class="col mt-3">

                    @include('session-messages')

                    <div class="card shadow-sm">

                        {{-- HEADER --}}

                        <div class="card-header">

                            <p class="fw-bold mb-0" style="font-size:20px">
                                Create Expense Type
                            </p>

                        </div>


                        {{-- BODY --}}

                        <div class="card-body">

                            <form
                                action="{{ route('expensetypes.store') }}"
                                method="POST">

                                @csrf


                                {{-- EXPENSE TYPE NAME --}}

                                <div class="mb-3">

                                    <label class="form-label fw-semibold">

                                        Expense Type Name

                                        <span class="text-danger">*</span>

                                    </label>

                                    <input
                                        type="text"
                                        name="expense_type_name"
                                        class="form-control"
                                        placeholder="e.g. Electricity"
                                        value="{{ old('expense_type_name') }}"
                                        required>

                                    @error('expense_type_name')

                                        <div class="text-danger small mt-1">
                                            {{ $message }}
                                        </div>

                                    @enderror

                                </div>


                                {{-- DESCRIPTION --}}
                                <div class="mb-3">

                                    <label class="form-label">
                                        Description
                                    </label>

                                    <textarea
                                        name="expense_type_description"
                                        class="form-control"
                                        rows="4"
                                        placeholder="Enter description...">{{ old('expense_type_description') }}</textarea>

                                    @error('expense_type_description')
                                        <div class="text-danger small mt-1">
                                            {{ $message }}
                                        </div>
                                    @enderror

                                </div>

                                {{-- BUTTONS --}}

                                <div class="d-flex flex-wrap">

                                    <button
                                        type="submit"
                                        class="btn btn-outline-primary">

                                        <i class="fa-solid fa-check me-1"></i>

                                        Create Expense Type

                                    </button>


                                    <a
                                        href="{{ route('expensetypes.index') }}"
                                        class="btn btn-outline-danger ms-2">

                                        <i class="fa-solid fa-xmark me-1"></i>

                                        Cancel

                                    </a>

                                </div>

                            </form>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>

@endsection