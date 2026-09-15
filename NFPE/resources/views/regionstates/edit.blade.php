@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <div class="card shadow-sm rounded-4">
                    <div class="card-header bg-seconary  rounded-top-4">
                        <p class="mb-0 fw-bold" style="font-size: 20px">@lang('localizationkeys.EditRegionStates')</p>
                    </div>

                    <div class="card-body px-4 py-3">
                        <form action="{{ route('regionstates.update', $regionstates->id) }}" method="POST">
                            @csrf
                            @method('PUT')
                            <div class="row">
                                <div class="mb-3 col-12 col-lg-6">
                                    <label for="region_state_name"
                                        class="form-label fw-semibold">@lang('localizationkeys.RegionName')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="region_state_name" id="region_state_name"
                                        class="my-form-control @error('region_state_name') is-invalid @enderror"
                                        value="{{ old('region_state_name', $regionstates->region_state_name) }}">
                                    @error('region_state_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="mb-3 col-12 col-lg-6">
                                    <label for="order_no"
                                        class="form-label fw-semibold">@lang('localizationkeys.OrderNo')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="order_no" id="order_no"
                                        class="my-form-control @error('order_no') is-invalid @enderror"
                                        value="{{ old('order_no', $regionstates->order_no) }}">
                                    @error('order_no')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            <div class="d-flex justify-content-start mt-4">
                                <button type="submit" class="btn btn-outline-primary btn-sm action-btn">
                                    @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ route('regionstates.index') }}"
                                    class="ms-2 btn btn-outline-danger btn-sm action-btn">
                                    @lang('localizationkeys.Cancel')
                                </a>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection