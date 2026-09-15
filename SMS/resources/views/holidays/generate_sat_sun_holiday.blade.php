@extends('layouts.app')

@section('content')
<style>
    .line-input {
        border: none;
        border-bottom: 2px solid #000;
        width: 250px;
        outline: none;
        padding: 2px 4px;
        background: transparent;
        font-size: 14px;
    }
</style>

<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')

        <div class="col-lg-10">
            <div class="row pt-2 mx-auto">
                <div class="col">
                    <p class="fw-bold mb-3" style="font-size:20px">
                        <i class="bi bi-megaphone"></i>
                        @lang('localizationkeys.GenerateSatSunHolidays')
                    </p>

                    @include('session-messages')

                    <div class="bg-white-10 p-4" style="border-radius:10px">
                        <form action="{{ route('holidays.store_generate_sat_sun_holiday') }}" method="POST">
                            @csrf
                            <input type="hidden" name="session_id" value="{{ $current_school_session_id }}">

                            <div class="row">
                                <!-- From Date -->
                                <div class="col-sm-12 col-lg-6 mb-3">
                                    <label for="from_date">From Date:</label>
                                    <input type="text"
                                           name="from_date"
                                           id="from_date"
                                           class="form-control @error('from_date') is-invalid @enderror"
                                           value="{{ old('from_date') }}" placeholder="dd/mm/yyyy"
                                           required>
                                    @error('from_date')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                <!-- To Date -->
                                <div class="col-sm-12 col-lg-6 mb-3">
                                    <label for="to_date">To Date:</label>
                                    <input type="text"
                                           name="to_date"
                                           id="to_date"
                                           class="form-control @error('to_date') is-invalid @enderror"
                                           value="{{ old('to_date') }}" placeholder="dd/mm/yyyy"
                                           required>
                                    @error('to_date')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>

                            <!-- Buttons -->
                            <div class="d-flex gap-2 mt-3">
                                <button type="submit" class="btn btn-outline-primary px-4">
                                    <i class="bi bi-check2"></i> @lang('localizationkeys.Save')
                                </button>

                                <a href="{{ route('holidays.index') }}" class="btn btn-outline-danger px-4">
                                    <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                                </a>
                            </div>
                        </form>
                    </div>

                </div>
            </div>

            @include('layouts.footer')
        </div>
    </div>
</div>
<script>
    flatpickr("#from_date", {
            enableTime: false,
            dateFormat: "d/m/Y"
        });
    flatpickr("#to_date", {
            enableTime: false,
            dateFormat: "d/m/Y"
        });
</script>
@endsection
