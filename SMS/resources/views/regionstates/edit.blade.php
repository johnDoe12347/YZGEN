@extends('layouts.app')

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
                                    class="form-control @error('region_state_name') is-invalid @enderror"
                                    value="{{ old('region_state_name', $regionstates->region_state_name) }}" required>
                                @error('region_state_name')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                            <div class="mb-3">
                                <label for="order_no" class="form-label fw-semibold">@lang('localizationkeys.OrderNo')</label>
                                <input type="text" name="order_no" id="order_no"
                                    class="form-control @error('order_no') is-invalid @enderror"
                                    value="{{ old('order_no', $regionstates->order_no) }}" required>
                                @error('order_no')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                           <div class="d-flex justify-content-start mt-4">
                                 <button type="submit" class="btn btn-outline-primary">
                                     @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ route('regionstates.index') }}" class="ms-2 btn btn-outline-danger">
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
