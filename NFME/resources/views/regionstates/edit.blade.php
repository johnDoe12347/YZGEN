@extends('layouts.app')
<style>
    .my-custom-form-control {
    width: 100%;
    height: 38px;                  /* same height as default Bootstrap select */
    font-size: 1rem;               /* standard Bootstrap font size */
    padding: 0.375rem 0.75rem;     /* similar to select box padding */
    border: 1px solid #ced4da;     /* same border color */
    border-radius: 0.25rem;        /* rounded corners */
    background-color: #fff;         /* white background */
    box-shadow: inset 0 1px 2px rgba(0,0,0,.075); /* subtle inner shadow */
}

.my-custom-form-control:focus {
    outline: none;
    border-color: #86b7fe;         /* Bootstrap focus border color */
    box-shadow: 0 0 0 0.2rem rgba(13,110,253,.25); /* Bootstrap focus shadow */
}
</style>
@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary  rounded-top-4">
                        <h4 class="mb-0">@lang('localizationkeys.EditRegionStates')</h4>
                    </div>

                    <div class="card-body px-4 py-3">
                        <form action="{{ route('regionstates.update', $regionstates->id) }}" method="POST">
                            @csrf
                            @method('PUT')

                            <div class="mb-3">
                                <label for="region_state_name" class="form-label fw-semibold">@lang('localizationkeys.RegionName')</label>
                                <input type="text" name="region_state_name" id="region_state_name"
                                    class="my-custom-form-control @error('region_state_name') is-invalid @enderror"
                                    value="{{ old('region_state_name', $regionstates->region_state_name) }}">
                                @error('region_state_name')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                            <div class="mb-3">
                                <label for="order_no" class="form-label fw-semibold">@lang('localizationkeys.OrderNo')</label>
                                <input type="text" name="order_no" id="order_no"
                                    class="my-custom-form-control @error('order_no') is-invalid @enderror"
                                    value="{{ old('order_no', $regionstates->order_no) }}">
                                @error('order_no')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                           <div class="d-flex justify-content-start mt-4">
                                 <button type="submit" class="btn btn-outline-primary">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ route('regionstates.index') }}" class="ms-2 btn btn-outline-danger">
                                    <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                                </a>   
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection
