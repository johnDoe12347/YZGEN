@extends('layouts.app')

@section('content')

<div class="container-fluid">

    <div class="row justify-content-start">

        @include('layouts.left-menu')

        <div class="col-lg-10">

            <div class="p-4">

                <h4 class="fw-bold mb-4">
                    Edit School Location
                </h4>

                <div class="card shadow-sm border-0">

                    <div class="card-body">

                        <form action="{{ route('schoolLocations.update', $schoolLocation->id) }}"
                              method="POST">

                            @csrf
                            @method('PUT')

                            <div class="row">

                                <div class="col-md-6 mb-3">

                                    <label class="form-label">
                                        School Name
                                    </label>

                                    <input type="text"
                                           name="school_name"
                                           value="{{ $schoolLocation->school_name }}"
                                           class="form-control"
                                           required>

                                </div>

                                <div class="col-md-3 mb-3">

                                    <label class="form-label">
                                        Open Time
                                    </label>

                                    <input type="time"
                                           name="school_open_time"
                                           value="{{ $schoolLocation->school_open_time }}"
                                           class="form-control"
                                           required>

                                </div>

                                <div class="col-md-3 mb-3">

                                    <label class="form-label">
                                        Close Time
                                    </label>

                                    <input type="time"
                                           name="school_close_time"
                                           value="{{ $schoolLocation->school_close_time }}"
                                           class="form-control"
                                           required>

                                </div>

                                <div class="col-md-6 mb-3">

                                    <label class="form-label">
                                        Latitude
                                    </label>

                                    <input type="text" name="latitude"  value="{{ $schoolLocation->latitude }}"
                                           class="form-control"
                                           required>
                                </div>

                                <div class="col-md-6 mb-3">

                                    <label class="form-label">
                                        Longitude
                                    </label>
                                    <input type="text" name="longitude" value="{{ $schoolLocation->longitude }}" class="form-control"  required>
                                </div>

                                <div class="col-md-4 mb-3">

                                    <label class="form-label">
                                        Allowed Radius
                                    </label>
                                    <input type="number" name="allowed_radius" value="{{ $schoolLocation->allowed_radius }}" class="form-control"  required>
                                </div>

                                <div class="col-md-4 mb-3">
                                    <label class="form-label">
                                        Late After
                                    </label>
                                    <input type="time"
                                           name="late_after"
                                           value="{{ $schoolLocation->late_after }}"
                                           class="form-control"
                                           required>
                                </div>

                                <div class="col-md-4 mb-3">
                                    <label class="form-label">
                                        Early Out Before
                                    </label>
                                    <input type="time" name="early_out_before" value="{{ $schoolLocation->early_out_before }}" class="form-control" required>
                                </div>

                            </div>

                            <button type="submit"
                                    class="btn btn-primary">
                                Update
                            </button>

                            <a href="{{ route('schoolLocations.index') }}"
                               class="btn btn-secondary">
                                Back
                            </a>

                        </form>

                    </div>

                </div>

            </div>

        </div>

    </div>

</div>

@endsection